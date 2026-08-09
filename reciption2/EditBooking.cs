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
using System.Configuration;

namespace StudentRole
{

    public partial class EditBooking : Form
    {
        private int _bookingId;



        public EditBooking(int bookingId)
        {
            InitializeComponent();
            _bookingId = bookingId;
            LoadFacilities();     
            LoadBookingDetails();

            foreach (var lbl in this.Controls.OfType<Label>())
            {
                lbl.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                lbl.ForeColor = Color.Black;
            }

            btnSave.BackColor = Color.SteelBlue;
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.FlatAppearance.BorderSize = 0;

            btnCancel.BackColor = Color.Gray;
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.FlatAppearance.BorderSize = 0;



        }

        private void LoadBookingDetails()
        {
            this.BackColor = Color.LightBlue;
            using (var cn = MyBookings.DB.Open())
            using (var cmd = new SqlCommand(
                "SELECT bookingDate, facilityID FROM booking WHERE bookingID=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", _bookingId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    dateTimePicker.Value = Convert.ToDateTime(reader["bookingDate"]);
                    comboFacility.SelectedValue = reader["facilityID"];
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var cn = MyBookings.DB.Open())
            using (var cmd = new SqlCommand(
                "UPDATE booking SET bookingDate=@date, facilityID=@fac WHERE bookingID=@id", cn))
            {
                cmd.Parameters.AddWithValue("@date", dateTimePicker.Value);
                cmd.Parameters.AddWithValue("@fac", comboFacility.SelectedValue);
                cmd.Parameters.AddWithValue("@id", _bookingId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Booking updated successfully!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void EditBooking_Load(object sender, EventArgs e)
        {
            // optional: extra initialization logic
        }

        private void comboFacility_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void LoadFacilities()
        {
            using (var cn = MyBookings.DB.Open())
            using (var cmd = new SqlCommand("SELECT facilityID, facilityName FROM facilities", cn))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                comboFacility.DataSource = dt;
                comboFacility.DisplayMember = "facilityName";  // what user sees
                comboFacility.ValueMember = "facilityID";      // actual value in DB
            }
        }

    }
}


