using Maintainance;
using Microsoft.VisualBasic.ApplicationServices;
using StudentRole;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ARFMS
{
    public partial class LOG_IN : UserControl
    {
        private Form1 _parentForm;
        public LOG_IN(Form1 parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["cs"].ToString());
            con.Open();

            string query = "SELECT COUNT(*) FROM users WHERE username = @username AND password = @password";
            SqlCommand cmd = new SqlCommand(query, con);

            // Add parameters to prevent SQL Injection
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                MessageBox.Show(" Login successful!", "Success");

                // redirect:
                query = "SELECT userID, username, role FROM users WHERE username = @username";
                cmd = new SqlCommand(query, con);

                // Add parameters to prevent SQL Injection
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userID = reader.GetInt32(0);
                        string username = reader.GetString(1);
                        string role = reader.GetString(2);

                        if (role.Equals("Manager"))
                        {
                            _parentForm.LoadPage(new Manager_assignment_.ManagerDashboard(_parentForm));
                        }
                        else if (role.Equals("Reception"))
                        {
                            _parentForm.LoadPage(new reciption2.reciptionDashboard(_parentForm, username));
                        }
                        else if (role.Equals("Maintenance"))
                        {
                            _parentForm.LoadPage(new Maintainance.MaintainanceDashboard(_parentForm, userID));
                        }
                        else if (role.Equals("Student"))
                        {
                            _parentForm.LoadPage(new StudentRole.StudentDashboard(_parentForm, username, userID));

                        }
                        else
                        {
                            MessageBox.Show(" Unknown role: " + role, "Error");
                        }
                    }
                    else
                    {
                        MessageBox.Show("User not found.", "Error");
                    }

                }
            }
            else
            {
                MessageBox.Show(" Invalid email or password!", "Error");
            }
        }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }
        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogIn.PerformClick();
            }
        }

    }
}

