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
    public partial class DeleteFacility : Form
    {
        public DeleteFacility()
        {
            InitializeComponent();
        }

        private void DeleteFacility_Load(object sender, EventArgs e)
        {
            getfunciton();
            List<string> facilityIDs = Facilities.GetAllFacilityIDs();
            foreach (string requestID in facilityIDs)
            {
                comboBox1.Items.Add(requestID);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Facilities obj1 = new Facilities(comboBox1.Text.ToString());
            MessageBox.Show(obj1.DeleteFacility());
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
