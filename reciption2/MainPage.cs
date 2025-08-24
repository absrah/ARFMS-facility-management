using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reciption2
{
    public partial class MainPage : UserControl
    {
        private Form1 _parentForm;
        private string _username;
        public MainPage(Form1 parentForm, string username)
        {
            InitializeComponent();
            _parentForm = parentForm;
            _username = username;
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            name.Text = "Welcome, " + _username;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new rManageStudents(_parentForm, _username));
        }

        private void bookingbtn_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new Booking(_parentForm, _username));
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new feedBack(_parentForm, _username));
        }

    }
}
