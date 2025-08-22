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
        public MainPage(Form1 parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }
        public MainPage()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new rManageStudents(_parentForm));
        }

        private void bookingbtn_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new Booking(_parentForm));
        }

        private void Feedback_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new feedBack(_parentForm));
        }
    }
}
