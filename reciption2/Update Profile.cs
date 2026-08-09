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

namespace StudentRole
{
    public partial class Update_Profile : UserControl
    {
        private int _userID;
        private string _userName;
        private ARFMS.Form1 _parentPage;

        public Update_Profile(ARFMS.Form1 parentPage, string username,int userID,string role)
        {
            InitializeComponent();
            _userID = userID;
            _userName = username;
            _parentPage = parentPage;
            this.btnSave.Click += new System.EventHandler(this.btnsave_Click);
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnCancelu.Click += new System.EventHandler(this.btnCancelu_Click);
            this.btnbacku.Click += new System.EventHandler(this.btnbacku_Click);

            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 0;
                btn.Height = 40;
                btn.Width = 120;

                btn.MouseEnter += (s, e) => btn.BackColor = Color.DodgerBlue;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.SteelBlue;
            }

            foreach (var txt in this.Controls.OfType<TextBox>())
            {
                txt.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = Color.White;
            }

            foreach (var lbl in this.Controls.OfType<Label>())
            {
                lbl.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                lbl.ForeColor = Color.Black;
            }
        }

        private void Update_Profile_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
            this.BackColor=Color.LightBlue;
        }

        private void LoadUserProfile()
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand("SELECT username, email, phone, password FROM users WHERE userID = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _userID);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            txtIDu.Text = _userID.ToString();
                            txtName.Text = rdr["username"].ToString();
                            txtEmail.Text = rdr["email"].ToString();
                            txtPhone.Text = rdr["phone"].ToString();
                            txtPassword.Text = rdr["password"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            _parentPage.LoadPage(new StudentDashboard(_parentPage, _userName, _userID));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Save button clicked!"); 
            if (ValidateInput())
            {
                SaveProfile();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required.");
                return false;
            }
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Invalid email format.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone is required.");
                return false;
            }
            if (!IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Invalid phone number.");
                return false;
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
        }

        private bool IsValidPhone(string phone)
        {
            string clean = new string(phone.Where(char.IsDigit).ToArray());
            return clean.Length >= 10 && clean.Length <= 15;
        }



        private void btnbacku_Click(object sender, EventArgs e)
        {
            // Go back to Dashboard
            _parentPage.LoadPage(new StudentDashboard(_parentPage, _userName, _userID));
        }

        private void SaveProfile()
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand(@"
                    UPDATE users 
                    SET username=@name, email=@mail, phone=@phone, password=@pwd
                    WHERE userID=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _userID);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@pwd", txtPassword.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Profile updated successfully!" : "No changes were made.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update profile: " + ex.Message);
            }
        }

        private void btnCancelu_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new StudentDashboard(_parentPage, _userName, _userID));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reset button clicked!"); // debug
            LoadUserProfile();
    
        
        }
    }


}