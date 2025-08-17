using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using System;

namespace reciption2
{
    public partial class Form1 : Form
    {

        SqlConnection connect;


        public Form1()
        {
            InitializeComponent();
            LoadPage(new MainPage(this));


            //string connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
            //connect = new SqlConnection(connStr);
            //connect.Open();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public void LoadPage(UserControl page)
        {
            panel1.Controls.Clear();
            page.Dock = DockStyle.Fill;
            panel1.Controls.Add(page);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        //private void button1_Click(object sender, EventArgs e)
        //{


        //    SqlCommand cmd = new SqlCommand("SELECT * FROM users", connect);
        //    using (SqlDataReader reader = cmd.ExecuteReader())
        //    {
        //        while (reader.Read())
        //        {
        //MessageBox.Show("hi");
            //            listView1.Items.Add(reader.GetValue(1).ToString());

            //        }
            //    }
        //}
    }
}
