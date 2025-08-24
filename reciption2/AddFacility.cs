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
    public partial class AddFacility : Form
    {
        public AddFacility()
        {
            InitializeComponent();
        }

        private void btnAddFacility_Click(object sender, EventArgs e)
        {
            Facilities facility = new Facilities(txtFacilityName.Text, txtDetails.Text, txtType.Text, txtRate.Text, txtLocation.Text, txtUniversity.Text);
            MessageBox.Show(facility.addFacility());
        }
    }
}
