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
    public partial class feedBack : UserControl
    {
        SqlConnection connect;
        SqlCommand cmd;
        private ARFMS.Form1 _parentForm;
        private string _username;

        public feedBack(ARFMS.Form1 parentForm, string username)
        {
            InitializeComponent();
            _parentForm = parentForm;

            string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            connect = new SqlConnection(connStr);
            connect.Open();
            this._username = username;
        }

        private void feedBack_Load(object sender, EventArgs e)
        {
            getData();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            filteration();
        }
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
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
            string order = "ReviewID DESC ";
            if (comboBox1.SelectedIndex == 0)
            {
                // order by ID (DESC)
                order = "ReviewID DESC ";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                // order by ID (ASC)
                order = "ReviewID ASC ";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                // Order by rating (DESC)
                order = "rating DESC ";

            }
            else if (comboBox1.SelectedIndex == 3)
            {
                // Order by rating (ASC)
                order = "rating ASC ";

            }


            getData(choose, input, order);
        }

        private void getData(int choose = 2, string whereParam = "", string order = "r.ID DESC ")
        {
            // filtration
            string whereStatment = "";
            if (choose == 0)
            {
                whereStatment = "WHERE u.username = @user ";
            }
            else if (choose == 1)
            {
                whereStatment = "WHERE f.facilityID = @fID ";
            }

            string orderBy = order;

            // get data methods
            listView1.Items.Clear();
            cmd = new SqlCommand("SELECT " +
                                    "r.ID AS ReviewID, " +
                                    "r.feedback, " +
                                    "r.rating AS Rate, " +
                                    "u.username AS StudentName, " +
                                    "f.facilityName AS FacilityName " +
                                "FROM review r " +
                                "JOIN users u ON r.userID = u.userID " +
                                "JOIN facilities f ON r.facilityID = f.facilityID " +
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

        private void button1_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new reciptionDashboard(_parentForm, _username));
        }

    }
}
