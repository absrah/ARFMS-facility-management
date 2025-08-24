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
    public partial class UpdateFacility : Form
    {
        public UpdateFacility()
        {
            InitializeComponent();
        }

        private void UpdateFacility_Load(object sender, EventArgs e)
        {
            getfunciton();
        }

        private void btnEditFacility_Click(object sender, EventArgs e)
        {
            Facilities facility = new Facilities(txtFacilityID.Text,txtFacilityName.Text,txtDetails.Text,txtType.Text,txtRate.Text,txtLocation.Text,txtUniversity.Text);
            MessageBox.Show(facility.updateFacility());
            richTextBox1.Clear();
            getfunciton();
        }

        private void getfunciton()
        {
            ArrayList facility = new ArrayList();

            facility = Facilities.viewAllFacilityDetails();
            foreach (var i in facility)
            {
                richTextBox1.AppendText(i.ToString());
            }
        }
    }
}
