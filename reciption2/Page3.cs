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
    public partial class Page3 : UserControl
    {
        private Form1 _parentForm;
        public Page3(Form1 parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
            label1.Text = "welcome to Page 3";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new MainPage(_parentForm));
        }
    }
}
