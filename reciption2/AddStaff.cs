using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Manager_assignment_
{
    public partial class AddStaff : Form
    {
        
        public AddStaff()
        {
            InitializeComponent();
            
        }

        private void AddStaff_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Staff obj1 = new Staff(txtStaffName.Text, txtPassword.Text, txtPhone.Text, txtEmail.Text,"Maintenance");
            MessageBox.Show(obj1.addStaff());
            
        }
    }
}
