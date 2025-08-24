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

    public partial class Review : Form
    {
        private int _userID;

        public Review(int userID)
        {
            InitializeComponent();
            _userID = userID;
            // this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
        }

        private void Review_Load(object sender, EventArgs e)
        {
            LoadFacilities();
            LoadRatings();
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
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
