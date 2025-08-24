using Microsoft.VisualBasic;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace reciption2
{
    public partial class rManageStudents : UserControl
    {
        SqlConnection connect;
        SqlCommand cmd;
        private ARFMS.Form1 _parentForm;
        private string _username;
        public rManageStudents(ARFMS.Form1 parentForm, string username)
        {
            InitializeComponent();
            _parentForm = parentForm;

            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            connect = new SqlConnection(connStr);
            connect.Open();
            _username = username;
        }

        private void Page1_Load(object sender, EventArgs e)
        {
            getData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new reciptionDashboard(_parentForm, _username));
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                string userID = selectedItem.SubItems[0].Text;
                string userName = selectedItem.SubItems[1].Text;

                DialogResult confirm = MessageBox.Show($"Delete user {userName} (ID: {userID})?",
                    "confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    DeleteStudent(userID);
                    listView1.Items.Remove(selectedItem);
                }
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string name = Interaction.InputBox(
                "Enter name:", "Add student");
            string password = Interaction.InputBox(
                "Enter password:", "Add student");
            string phone = Interaction.InputBox(
                "Enter phone:", "Add student");
            string email = Interaction.InputBox(
                "Enter email:", "Add student");

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(password)
                && !string.IsNullOrWhiteSpace(phone) && !string.IsNullOrWhiteSpace(email))
            {
                AddUser(name, password, phone, email);

                MessageBox.Show($"user '{name}'\n with email:'{email}'\n and phone number '{phone}'\n and '{password}' password added successfully ",
                "Wrong Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

                // add to listbox
                listView1.Items.Clear();
                getData();
            }
            else
            {
                MessageBox.Show("Data Not completed",
                    "Wrong Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void getData()
        {

            cmd = new SqlCommand("SELECT userID, username, phone, email " +
                            "FROM users WHERE role = 'student'", connect);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader.GetValue(0).ToString());
                    item.SubItems.Add(reader.GetValue(1).ToString());
                    item.SubItems.Add(reader.GetValue(2).ToString());
                    item.SubItems.Add(reader.GetValue(3).ToString());
                    listView1.Items.Add(item);

                }
            }
        }

        private void DeleteStudent(string userID)
        {
            string query = "DELETE FROM users WHERE userID = @id";
            cmd = new SqlCommand(query, connect);
            cmd.Parameters.AddWithValue("@id", userID);
            cmd.ExecuteNonQuery();
        }

        private void AddUser(string name, string password, string phone, string email)
        {
            string query = "INSERT INTO users VALUES(@n, @p, @ph, @e, 'Student')";
            cmd = new SqlCommand(query, connect);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@ph", phone);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.ExecuteNonQuery();
        }
    }
}
