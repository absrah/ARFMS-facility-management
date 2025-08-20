using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reciption2
{
    public partial class Booking : UserControl
    {
        SqlConnection connect;
        SqlCommand cmd;
        private Form1 _parentForm;
        int changedFromList = 0;
        public Booking(Form1 parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;

            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            connect = new SqlConnection(connStr);
            connect.Open();
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            getData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new MainPage(_parentForm));
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                string bookingID = selectedItem.SubItems[0].Text;
                string studentName = selectedItem.SubItems[1].Text;
                string facilityName = selectedItem.SubItems[2].Text;
                string bookingStatus = selectedItem.SubItems[3].Text;
                string paymentStatus = selectedItem.SubItems[4].Text;
                //MessageBox.Show($"Booking ID: {bookingID}\n" +
                //                $"Student Name: {studentName}\n" +
                //                $"Facility Name: {facilityName}\n" +
                //                $"Booking Status: {bookingStatus}\n" +
                //                $"Payment Status: {paymentStatus}",
                //                "Booking Details",
                //                MessageBoxButtons.OK,
                //                MessageBoxIcon.Information);

                // to differ update combo from user and from listbox
                changedFromList = 1;
                // Update the text boxes with the selected booking details
                int acbi = -1;
                if (bookingStatus == "accept")
                {
                    acbi = 0;
                }
                else if (bookingStatus == "waiting")
                {
                    acbi = 1;
                }
                else if (bookingStatus == "denied")
                {
                    acbi = 2;
                }

                acceptionComboBox.SelectedIndex = acbi;
                acceptionComboBox.Enabled = true;

                // Update the payment status combo box based on the selected booking
                int pcbi = -1;
                if (paymentStatus == "Paid")
                {
                    pcbi = 0;
                    receiptsButton.Enabled = true; // Enable receipts button if payment is made
                    receiptsButton.BackColor = Color.Green;
                    receiptsButton.ForeColor = Color.White;
                }
                else if (paymentStatus == "none Paid")
                {
                    pcbi = 1;
                    receiptsButton.Enabled = false; // Disable receipts button if payment is not made
                    receiptsButton.BackColor = Color.Gray;
                    receiptsButton.ForeColor = Color.DarkGray;
                }

                paymentComboBox.SelectedIndex = pcbi;
                paymentComboBox.Enabled = true;

                changedFromList = 0;

            }
            else
            {
                changedFromList = 1;
                // Reset if no item is selected
                acceptionComboBox.SelectedIndex = -1;
                acceptionComboBox.Enabled = false;

                paymentComboBox.SelectedIndex = -1;
                paymentComboBox.Enabled = false;

                receiptsButton.Enabled = false;
                receiptsButton.BackColor = Color.Gray;
                receiptsButton.ForeColor = Color.DarkGray;
                changedFromList = 0;
            }
        }

        private void receiptsButton_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Generating receipts", "Receipts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ListViewItem selectedItem = listView1.SelectedItems[0];
            string bookingID = selectedItem.SubItems[0].Text;
            recipt r = new recipt(bookingID);
            r.Show();

        }

        private void acceptionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changedFromList == 0)
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    ListViewItem selectedItem = listView1.SelectedItems[0];
                    string bookingID = selectedItem.SubItems[0].Text;

                    if (paymentComboBox.SelectedIndex == 0 && acceptionComboBox.SelectedIndex != 0)
                    {
                        MessageBox.Show("Payement alrady done", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        acceptionComboBox.SelectedIndex = 0;
                    }
                    else
                    {
                        cmd = new SqlCommand("UPDATE booking SET status = @status WHERE bookingID = @id;", connect);
                        cmd.Parameters.AddWithValue("@status", acceptionComboBox.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@id", bookingID);
                        cmd.ExecuteNonQuery();

                        getData();
                    }

                }
                else
                {
                    MessageBox.Show("Error: no item selected");
                }
            }
        }

        private void paymentComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changedFromList == 0)
            {
                if (listView1.SelectedItems.Count > 0)
                {
                    string paymentStatus = paymentComboBox.SelectedItem.ToString();
                    string acceptationStatus = acceptionComboBox.SelectedItem.ToString();
                    ListViewItem selectedItem = listView1.SelectedItems[0];
                    string bookingID = selectedItem.SubItems[0].Text;

                    if (paymentComboBox.SelectedIndex == 0 && acceptationStatus.Equals("accept") || paymentComboBox.SelectedIndex == 1)
                    {
                        cmd = new SqlCommand("UPDATE booking SET paymentStatus = @status WHERE bookingID = @id;", connect);
                        cmd.Parameters.AddWithValue("@status", paymentStatus);
                        cmd.Parameters.AddWithValue("@id", bookingID);
                        cmd.ExecuteNonQuery();

                        getData();
                    }
                    else
                    {
                        MessageBox.Show("booking not accepted", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        paymentComboBox.SelectedIndex = 1;
                    }

                }
                else
                {
                    MessageBox.Show("Error: no item selected");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            filteration();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filteration();
        }

        // functions

        private void filteration()
        {
            string input = searchBox1.Text;
            int test;
            int choose = 2; // if 0 by username, if 1 search by facility code
            if (!string.IsNullOrEmpty(input))
            {
                if (int.TryParse(input, out test))
                {
                    choose = 1;
                }
                else
                {
                    choose = 0;
                }
            }

            // order:
            string order = "";
            if (comboBox1.SelectedIndex == 0)
            {
                // order by ID (DESC)
                order = "b.bookingID DESC ";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                // order by ID (ASC)
                order = "b.bookingID ASC ";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                // Order by acception status (DESC)
                order = "bookingStatus DESC ";

            }
            else if (comboBox1.SelectedIndex == 3)
            {
                // Order by acception status (ASC)
                order = "bookingStatus ASC ";

            }
            else if (comboBox1.SelectedIndex == 4)
            {
                // Order by payment status (DESC)
                order = "b.paymentStatus DESC ";

            }
            else if (comboBox1.SelectedIndex == 5)
            {
                // Order by payment status (ASC)
                order = "b.paymentStatus ASC ";

            }


            getData(choose, input, order);
        }

        private void getData(int choose = 2, string whereParam = "", string order = "b.bookingDate DESC, b.bookingID DESC ")
        {
            // filtration
            string whereStatment = "";
            if (choose == 0)
            {
                whereStatment = "WHERE u.username = @user ";
            }
            else if (choose == 1)
            {
                whereStatment = "WHERE b.facilityID = @fID ";
            }

            string orderBy = order;

            // get data methods
            listView1.Items.Clear();
            cmd = new SqlCommand("SELECT " +
                                    "b.bookingID, " +
                                    "u.username AS studentName, " +
                                    "f.facilityName, " +
                                    "b.status AS bookingStatus, " +
                                    "b.paymentStatus " +
                                "FROM booking b " +
                                "JOIN users u ON b.userID = u.userID " +
                                "JOIN facilities f ON b.facilityID = f.facilityID " +
                                whereStatment +
                                "ORDER BY " + orderBy, connect);

            if (choose == 0)
            {
                cmd.Parameters.AddWithValue("@user", whereParam);
            }
            else if (choose == 1)
            {
                cmd.Parameters.AddWithValue("@fID", whereParam);
            }

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader.GetValue(0).ToString());
                    item.SubItems.Add(reader.GetValue(1).ToString());
                    item.SubItems.Add(reader.GetValue(2).ToString());
                    item.SubItems.Add(reader.GetValue(3).ToString());
                    item.SubItems.Add(reader.GetValue(4).ToString());
                    listView1.Items.Add(item);
                }
            }
        }
    }
}
