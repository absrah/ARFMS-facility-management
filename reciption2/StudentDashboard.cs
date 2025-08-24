using Microsoft.VisualBasic.ApplicationServices;
using reciption2;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace StudentRole
{
    public partial class StudentDashboard : UserControl
    {
        private StudentCtx _current;
        public readonly int _studentId;
        private reciption2.Form1 _parentForm;
        public StudentDashboard()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome!";
            lblTitle.Text = "Your ID: -"; 
        }

        // Constructor for logged in user
        public StudentDashboard(reciption2.Form1 parentForm, string name, int userID)
        {
            InitializeComponent();
            _parentForm = parentForm;
            SetCurrentStudent(new StudentCtx { Name = name, UserID = userID, Role = "Student" });
        }

        public void SetCurrentStudent(StudentCtx s)
        {
            lblWelcome.Text = "Welcome!";
            lblTitle.Text = "Your ID: -";

            _current = s;
            lblWelcome.Text = $"Welcome, {s.Name}!";
            lblTitle.Text = $"Your ID: {s.UserID}";
        }


        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                using (var cn = DB.Open())
                {
                    // test connection
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB connection failed: " + ex.Message);
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                _parentForm.LoadPage(new reciption2.LOG_IN(_parentForm));
            }
        }

        private void btnSearchFacilities_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string userName = _current?.Name ?? "Not Defined";
            _parentForm.LoadPage(new SearchFacilities(_parentForm, userName, userId));
        }

        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string userName = _current?.Name ?? "Not Defined";
            _parentForm.LoadPage(new MyBookings(_parentForm, userName, userId));
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string role = _current?.Role ?? "Student";

            var f = new Update_Profile(userId, role);
            f.Show();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            var f = new Review(userId);   
            f.Show();
        }
    }
}