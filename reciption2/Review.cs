using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRole
{

    public partial class Review : UserControl
    {
        private int _userID;
        private string _userName;
        private ARFMS.Form1 _parentPage;

        public Review(ARFMS.Form1 parentPage, string username, int userID)
        {
            InitializeComponent();
            _userID = userID;
            _userName = username;
            _parentPage = parentPage;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            cmbFacility.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            txtFeedback.Font = new Font("Segoe UI", 11);
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 0;

                btn.MouseEnter += (s, e) => btn.BackColor = Color.DodgerBlue;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.SteelBlue;

            }
        }

        private void Review_Load(object sender, EventArgs e)
        {
            LoadFacilities();
            LoadRatings();
            this.BackColor = Color.LightBlue;
        }

        // Load facilities into dropdown
        private void LoadFacilities()
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand("SELECT facilityID, facilityName FROM facilities", cn))
                using (var rdr = cmd.ExecuteReader())
                {
                    var dt = new DataTable();
                    dt.Load(rdr);

                    cmbFacility.DataSource = dt;
                    cmbFacility.DisplayMember = "facilityName"; // what student sees
                    cmbFacility.ValueMember = "facilityID";     // actual ID
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load facilities: " + ex.Message);
            }
        }

        // Populate rating combo box with 1–5
        private void LoadRatings()
        {
            cmbRating.Items.Clear();
            for (int i = 1; i <= 5; i++)
            {
                cmbRating.Items.Add(i);
            }
            cmbRating.SelectedIndex = 4; // default = 5 stars
        }

        
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbFacility.SelectedValue == null || cmbRating.SelectedItem == null || string.IsNullOrWhiteSpace(txtFeedback.Text))
            {
                MessageBox.Show("Please fill all fields before submitting.");
                return;
            }

            int facilityID = (int)cmbFacility.SelectedValue;
            int rating = (int)cmbRating.SelectedItem;
            string feedback = txtFeedback.Text.Trim();

            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO review (userID, facilityID, feedback, rating)
                    VALUES (@userID, @facilityID, @feedback, @rating);", cn))
                {
                    cmd.Parameters.AddWithValue("@userID", _userID);
                    cmd.Parameters.AddWithValue("@facilityID", facilityID);
                    cmd.Parameters.AddWithValue("@feedback", feedback);
                    cmd.Parameters.AddWithValue("@rating", rating);

                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "✅ Review submitted!" : "⚠️ Review failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving review: " + ex.Message);
            }
        }

        // Handle back to dashboard
        private void btnCancel_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new StudentDashboard(_parentPage, _userName, _userID));
        }
    }
}
