using Microsoft.VisualBasic.ApplicationServices;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace StudentRole
{
    public partial class StudentDashboard : UserControl
    {
        private StudentCtx _current;
        public readonly int _studentId;
        private ARFMS.Form1 _parentPage;
        public StudentDashboard(ARFMS.Form1 parentPage, string name, int studentID)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome!";
            lblTitle.Text = "Your ID: -";
            _current = new StudentCtx { Name = "Guest", UserID = 0, Role = "Student" };
            // _current = new StudentCtx { Name = name, UserID = studentID, Role = "Student" };

            _parentPage = parentPage;
            _studentId = studentID;
            
            SetCurrentStudent(new StudentCtx { Name = name, UserID = studentID, Role = "Student" });
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 0;

                // Hover effect
                btn.MouseEnter += (s, e) => btn.BackColor = Color.MidnightBlue;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.SteelBlue;
                lblWelcome.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblWelcome.ForeColor = Color.DarkBlue;

                lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                lblTitle.ForeColor = Color.Black;

                TableLayoutPanel layout = new TableLayoutPanel();
                layout.Dock = DockStyle.Fill;
                layout.RowCount = 3;
                layout.ColumnCount = 2;
                layout.Padding = new Padding(20);
                layout.AutoSize = true;

            }
        }

        public void SetCurrentStudent(StudentCtx s)
        {
            _current = s;
            lblWelcome.Text = $"Welcome, {s.Name}!";
            lblTitle.Text = $"Your ID: {s.UserID}";
        }



        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            _parentPage.BackColor = Color.LightBlue;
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
                _parentPage.LoadPage(new ARFMS.LOG_IN(_parentPage));
            }
        }

        private void btnSearchFacilities_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string userName = _current?.Name ?? "Student";
            _parentPage.LoadPage(new SearchFacilities(_parentPage, userName, userId));
        }

        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string userName = _current?.Name ?? "Student";
            _parentPage.LoadPage(new MyBookings(_parentPage, userName, userId));
            
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string role = _current?.Role ?? "Student";
            string userName = _current?.Name ?? "Student";
            _parentPage.LoadPage(new Update_Profile(_parentPage, userName, userId, role));
            
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            int userId = _current?.UserID ?? 0;
            string userName = _current?.Name ?? "Student";
            _parentPage.LoadPage(new Review(_parentPage, userName, userId));
        }
    }
}