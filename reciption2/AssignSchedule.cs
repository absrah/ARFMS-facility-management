using System;
using System.Collections;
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
    public partial class AssignSchedule : Form
    {
        public AssignSchedule()
        {
            InitializeComponent();
        }

        private void AssignSchedule_Load(object sender, EventArgs e)
        {
            getFunction();
        }


        private void btnAssign_Click(object sender, EventArgs e)
        {
            StaffSchedule obj1 = new StaffSchedule(txtDateTime.Text, txtStaffID.Text, txtFacilityID.Text, "pending");
            MessageBox.Show(obj1.assignSchedule());
            txtListOfFacilities.Clear();
            getFunction();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void getFunction()
        {
            ArrayList viewStaff = new ArrayList();
            viewStaff = StaffSchedule.viewStaff();
            foreach (var i in viewStaff)
            {
                txtListOfStaff.AppendText(i.ToString());
            }
            ArrayList facility = new ArrayList();

            facility = Facilities.viewAllFacilityDetails();
            foreach (var i in facility)
            {
                txtListOfFacilities.AppendText(i.ToString());
            }
        }
    }
}