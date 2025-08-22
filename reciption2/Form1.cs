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
        }

        public void LoadPage(UserControl page)
        {
            panel1.Controls.Clear();
            page.Dock = DockStyle.Fill;
            panel1.Controls.Add(page);
        }


    }
}
