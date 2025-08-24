using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Manager_assignment_
{
    public partial class ApproveRequest : Form
    {
        public ApproveRequest()
        {
            InitializeComponent();
        }

        private void ApproveRequest_Load(object sender, EventArgs e)
        {
            getfunciton();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            RepairRequestApproval obj1 = new RepairRequestApproval(txtRepairID.Text, "Approved");
            MessageBox.Show(obj1.ApproveDeclineRequest());
            txtListOfRequests.Clear();
            getfunciton();

        }

        private void btnDecline_Click(object sender, EventArgs e)
        {
            RepairRequestApproval obj1 = new RepairRequestApproval(txtRepairID.Text, "Declined");
            MessageBox.Show(obj1.ApproveDeclineRequest());
            txtListOfRequests.Clear();
            getfunciton();
        }

        private void getfunciton()
        {
            ArrayList request = new ArrayList();

            request = RepairRequestApproval.viewRequests();
            foreach (var i in request)
            {
                txtListOfRequests.AppendText(i.ToString());
            }
            List<string> requestIDs = RepairRequestApproval.GetAllRequestIDs();
            foreach (string requestID in requestIDs)
            {
                txtRepairID.Items.Add(requestID);
            }
        }
    }
}
