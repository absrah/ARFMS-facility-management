using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reciption2
{
    public partial class recipt : Form
    {
        SqlConnection connect;
        SqlCommand cmd;

        //string bookingDateVar;
        //string usernameVar;
        //string phoneVar;
        //string emailVar;
        //string facilityNameVar;
        //string AmountPaidVar;
        string bookingIDVar;
        public recipt(string bookingID)
        {
            InitializeComponent();

            //this.bookingDateVar = bookingDate;
            //this.usernameVar = username;
            //this.phoneVar = phone;
            //this.emailVar = email;
            //this.facilityNameVar = facilityName;
            //this.AmountPaidVar = amountPaid;
            this.bookingIDVar = bookingID;

            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            connect = new SqlConnection(connStr);
            connect.Open();
        }

        private void recipt_Load(object sender, EventArgs e)
        {
            cmd = new SqlCommand("SELECT b.bookingDate, u.username, u.phone, u.email, f.facilityName, " +
                " b.AmountPaid, b.bookingID " +
                "FROM booking b " +
                "JOIN users u ON b.userID = u.userID " +
                "JOIN facilities f ON b.facilityID = f.facilityID " +
                "WHERE b.bookingID = @id", connect);

            cmd.Parameters.AddWithValue("@id", bookingIDVar);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    date.Text = reader.GetValue(0).ToString();
                    studentName.Text = reader.GetValue(1).ToString();
                    studentPhone.Text = reader.GetValue(2).ToString();
                    studentEmail.Text = reader.GetValue(3).ToString();
                    facilityName.Text = reader.GetValue(4).ToString();
                    price.Text = reader.GetValue(5).ToString();
                    ID.Text = reader.GetValue(6).ToString();
                }
            }
            connect.Close(); // TODO
        }
    }
}
