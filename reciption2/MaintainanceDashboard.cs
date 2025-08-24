using reciption2;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Maintainance
{
    public partial class MaintainanceDashboard : UserControl
    {
        private reciption2.Form1 _parentForm;
        private int _currentUserId; // Store the logged-in user's ID
        public MaintainanceDashboard(reciption2.Form1 parentForm, int currentUserId)
        {
            InitializeComponent();
            _parentForm = parentForm;
            this._currentUserId = currentUserId;
        }

        // ====== Menu: Exit ======
        private void miExit_Click(object? sender, EventArgs e)
        {
            _parentForm.LoadPage(new reciption2.LOG_IN(_parentForm));
        }

        // ====== Menu: My Schedule ======
        private void miMySchedule_Click(object? sender, EventArgs e)
        {
            _parentForm.LoadPage(new MyScheduleForm(_parentForm, _currentUserId));
        }

        // ====== Optional: Sidebar Button: My Schedule ======
        private void btnMySchedule_Click(object? sender, EventArgs e)
        {
            _parentForm.LoadPage(new MyScheduleForm(_parentForm, _currentUserId));
        }

        // ====== Optional: keyboard shortcut Ctrl+1 ======
        private void Dashboard_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1)
            {
                _parentForm.LoadPage(new MyScheduleForm(_parentForm, _currentUserId));
            }
        }

        // ====== About ======
        private void miAbout_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("ARFMS – Maintenance Staff Module\n© Your Team",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblHeader_Click(object? sender, EventArgs e)
        {
            // no-op
        }

        
        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
         "  Are you sure you want to log out?",   // message
         "Confirm Logout",                      // title of the box
            MessageBoxButtons.YesNo,               // buttons shown
         MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _parentForm.LoadPage(new reciption2.LOG_IN(_parentForm));
            }

        }

        private void btnSupplies_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new SupplyRequestForm(_parentForm, _currentUserId));
        }

        private void miSupplyRequests_Click(object? sender, EventArgs e)
        {
            _parentForm.LoadPage(new SupplyRequestForm(_parentForm, _currentUserId));
        }

        private void btnRepair_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new RepairForm(_parentForm, _currentUserId));

        }

        private void btnTasks_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new MaintenanceTasksForm(_parentForm, _currentUserId));
        }
    }
}

