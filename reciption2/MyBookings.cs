using System;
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
    public partial class MyBookings : UserControl
    {
        public static class DB
        {
            public static SqlConnection Open()
            {
                string connString = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
                var cn = new SqlConnection(connString);
                cn.Open();
                return cn;
            }
        }

        private ARFMS.Form1 _parentPage;
        private int _studentID;
        private string _studentName;

        public MyBookings(ARFMS.Form1 parentPage, string studentName, int studentID)
        {
            InitializeComponent();
            _studentID = studentID;
            _studentName = studentName;
            _parentPage = parentPage;


            btndelete.Click += btndelete_Click;
            btnView.Click += btnView_Click;
            btnEdit.Click += btnEdit_Click;
            btnPay.Click += btnPay_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnbackk.Click += btnbackk_Click;
            lblstudent.ForeColor = Color.Black;

            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 0;
                btn.Height = 40;
                btn.Width = 190;

                btn.MouseEnter += (s, e) => btn.BackColor = Color.DodgerBlue;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.SteelBlue;
            }

        }

        private void MyBookings_Load(object sender, EventArgs e)
        {
            LoadStudentInfo();
            LoadBookings();
            SetupDataGridView();
            this.BackColor = Color.LightBlue;
            dgvMyBookings.SelectionChanged += dgvMyBookings_SelectionChanged;
            UpdateButtonStates();
        }

        private void LoadStudentInfo()
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand("SELECT studentName FROM students WHERE studentID = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", _studentID);
                    var result = cmd.ExecuteScalar();

                    lblstudent.Text = result != null
                        ? "Student: " + result.ToString()
                        : "Student: ID " + _studentID;
                }
            }
            catch
            {
                lblstudent.Text = "Student: ID " + _studentID;
            }
        }

        private void SetupDataGridView()
        {
            dgvMyBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyBookings.MultiSelect = false;
            dgvMyBookings.ReadOnly = true;
            dgvMyBookings.AllowUserToAddRows = false;
            dgvMyBookings.AllowUserToDeleteRows = false;
        }

        private void LoadBookings()
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand(@"
                    SELECT 
                        b.bookingID,
                        f.facilityName AS 'Facility',
                        b.bookingDate AS 'Date',
                        b.status AS 'Status',
                        b.paymentStatus AS 'Payment Status',
                        b.AmountPaid AS 'Amount Paid'
                    FROM booking b
                    INNER JOIN facilities f ON b.facilityID = f.facilityID
                    WHERE b.userID = @studentID
                    ORDER BY b.bookingDate DESC", cn))
                {
                    cmd.Parameters.AddWithValue("@studentID", _studentID);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        da.Fill(table);
                        dgvMyBookings.DataSource = table;

                        if (dgvMyBookings.Rows.Count > 0)
                            dgvMyBookings.Rows[0].Selected = true;
                    }
                }

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load bookings: " + ex.Message);
            }
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dgvMyBookings.SelectedRows.Count > 0;
            btndelete.Enabled = hasSelection;
            btnView.Enabled = hasSelection;
            btnEdit.Enabled = false;
            btnPay.Enabled = false;

            if (hasSelection)
            {
                var row = dgvMyBookings.SelectedRows[0];
                string status = row.Cells["Status"].Value?.ToString().ToLower() ?? "";
                string paymentStatus = row.Cells["Payment Status"].Value?.ToString().ToLower() ?? "";
                DateTime bookingDate = Convert.ToDateTime(row.Cells["Date"].Value);

                // ✅ allow deleting cancelled + pending + waiting + future bookings
                btndelete.Enabled =
                   
                    status == "pending" ||
                   
                   
                    bookingDate >= DateTime.Today;

                // ✅ only allow edit if pending + unpaid + future
                btnEdit.Enabled =
                    (status == "pending" || status == "waiting") &&
                    paymentStatus == "none paid" &&
                    bookingDate >= DateTime.Today;

                // ✅ only allow pay if pending + unpaid
                btnPay.Enabled =
                    (status == "pending" || status == "waiting") &&
                    paymentStatus == "none paid";
            }
        }

        private void dgvMyBookings_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.SelectedRows.Count == 0) return;

            var row = dgvMyBookings.SelectedRows[0];
            int bookingID = Convert.ToInt32(row.Cells["bookingID"].Value);
            string facilityName = row.Cells["Facility"].Value?.ToString();
            DateTime bookingDate = Convert.ToDateTime(row.Cells["Date"].Value);

            var result = MessageBox.Show(
                $"Are you sure you want to DELETE this booking?\n\nFacility: {facilityName}\nDate: {bookingDate:dd/MM/yyyy}",
                "Delete Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
                deleteBooking(bookingID);
        }

        private void deleteBooking(int bookingID)
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand("DELETE FROM booking WHERE bookingID = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", bookingID);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Booking deleted.");
                    else
                        MessageBox.Show("No booking found to delete.");
                }

                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting booking: " + ex.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.SelectedRows.Count == 0) return;
            var row = dgvMyBookings.SelectedRows[0];

            string details =
                $"Facility: {row.Cells["Facility"].Value}\n" +
                $"Date: {Convert.ToDateTime(row.Cells["Date"].Value):dd/MM/yyyy}\n" +
                $"Status: {row.Cells["Status"].Value}\n" +
                $"Payment Status: {row.Cells["Payment Status"].Value}\n" +
                $"Amount Paid: RM {Convert.ToDecimal(row.Cells["Amount Paid"].Value):F2}";

            MessageBox.Show(details, "Booking Details");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.SelectedRows.Count == 0) return;

            var row = dgvMyBookings.SelectedRows[0];
            int bookingID = Convert.ToInt32(row.Cells["bookingID"].Value);
            DateTime bookingDate = Convert.ToDateTime(row.Cells["Date"].Value);

            string status = row.Cells["Status"].Value?.ToString().ToLower() ?? "";
            string paymentStatus = row.Cells["Payment Status"].Value?.ToString().ToLower() ?? "";

            if (status != "pending" || paymentStatus != "none paid" || bookingDate < DateTime.Today)
            {
                MessageBox.Show("Only unpaid pending bookings in the future can be edited.");
                return;
            }

            // Open EditBooking form
            EditBooking editForm = new EditBooking(bookingID);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadBookings(); // Refresh after editing
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.SelectedRows.Count == 0) return;

            var row = dgvMyBookings.SelectedRows[0];
            int bookingID = Convert.ToInt32(row.Cells["bookingID"].Value);
            string paymentStatus = row.Cells["Payment Status"].Value?.ToString().ToLower() ?? "";
            decimal totalCost = Convert.ToDecimal(row.Cells["Amount Paid"].Value);
            string status = row.Cells["Status"].Value?.ToString().ToLower() ?? "";

            if (!(status == "pending" && paymentStatus == "none paid"))
            {
                MessageBox.Show("Only unpaid pending bookings can be paid.");
                return;
            }

            var result = MessageBox.Show(
                $"Proceed with payment?\n\nAmount: RM {totalCost:F2}",
                "Payment Confirmation", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var cn = DB.Open())
                    using (var cmd = new SqlCommand(
                        "UPDATE booking SET status = 'accept', paymentStatus = 'Paid', AmountPaid = @amount WHERE bookingID = @id", cn))
                    {
                        cmd.Parameters.AddWithValue("@id", bookingID);
                        cmd.Parameters.AddWithValue("@amount", totalCost);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Payment successful!");
                    LoadBookings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during payment: " + ex.Message);
                }
            }
        }

        private void btnbackk_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new StudentDashboard(_parentPage, _studentName, _studentID));
        }
        private void lblstudent_Click(object sender, EventArgs e)
        {
            // Not used anymore
        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            // Old cancel button - no longer used
        }

        private void dgvMyBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Not used
        }

        private void lblmyTitle_Click(object sender, EventArgs e)
        {
            // Not used
        }




    }

}


