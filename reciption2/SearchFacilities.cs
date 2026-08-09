
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRole
{
    public partial class SearchFacilities : UserControl
    {
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO:
        }
        private void dgvFacilities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        // optional: keep who is logged in
        private readonly int _studentId;
        private readonly string _studentName;
        private ARFMS.Form1 _parentPage;

        // If you want to know which student opened the form
        public SearchFacilities(ARFMS.Form1 parentPage, string studentName, int studentId)
        {
            InitializeComponent();
            _studentId = studentId;
            _studentName = studentName;
            lblsearch.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblsearch.ForeColor = Color.DarkSlateBlue;

            _parentPage = parentPage;

            WireEvents();
            PrepGrid();
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.FlatAppearance.BorderSize = 0;

                btn.MouseEnter += (s, e) => btn.BackColor = Color.MidnightBlue;
                btn.MouseLeave += (s, e) => btn.BackColor = Color.SteelBlue;
            }
            dgvFacilities.BackgroundColor = Color.White;
            dgvFacilities.DefaultCellStyle.BackColor = Color.White;
            dgvFacilities.DefaultCellStyle.ForeColor = Color.Black;
            dgvFacilities.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvFacilities.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            dgvFacilities.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFacilities.EnableHeadersVisualStyles = false;
        }

        // If you don't want/need the student id, also keep the default ctor:
        public SearchFacilities()
        {
        }

        private void WireEvents()
        {
            this.Load += SearchFacilities_Load;
            btnSearch.Click += btnSearch_Click;
            btnBack.Click += btnBack_Click;
            btnBook.Click += btnBook_Click;
            dgvFacilities.CellDoubleClick += dgvFacilities_CellDoubleClick;
        }

        private void PrepGrid()
        {
            dgvFacilities.ReadOnly = true;
            dgvFacilities.AllowUserToAddRows = false;
            dgvFacilities.AllowUserToDeleteRows = false;
            dgvFacilities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacilities.MultiSelect = false;
            dgvFacilities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SearchFacilities_Load(object sender, EventArgs e)
        {
            LoadFilters();
            LoadFacilities(null, null);
            this.BackColor = Color.LightBlue;
        }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            string uni = cmbUni.SelectedItem?.ToString();
            string type = cmbType.SelectedItem?.ToString();

            if (string.Equals(uni, "(All)", StringComparison.OrdinalIgnoreCase)) uni = null;
            if (string.Equals(type, "(All)", StringComparison.OrdinalIgnoreCase)) type = null;

            LoadFacilities(uni, type);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new StudentDashboard(_parentPage, _studentName, _studentId));
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            var row = dgvFacilities.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Please select a facility first.");
                return;
            }

            int facilityId = Convert.ToInt32(row.Cells["facilityID"].Value);
            DateTime selectedDate = datetime.Value.Date;  // 👈 your DateTimePicker control

            // Validation: don't allow past dates
            if (selectedDate < DateTime.Today)
            {
                MessageBox.Show("You cannot book for a past date.");
                return;
            }

            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand(@"
            INSERT INTO booking (facilityID, userID, AmountPaid, bookingDate, status, paymentStatus)
            VALUES (@f, @u, @amt, @date, 'Pending', 'none Paid');", cn))
                {
                    cmd.Parameters.AddWithValue("@f", facilityId);
                    cmd.Parameters.AddWithValue("@u", _studentId);
                    decimal rate = Convert.ToDecimal(row.Cells["rate"].Value);
                    cmd.Parameters.AddWithValue("@amt", rate);
                    cmd.Parameters.AddWithValue("@date", selectedDate);  // 👈 use selected date

                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Booking created!" : "Booking failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating booking: " + ex.Message);
            }
        }

        private void dgvFacilities_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnBook_Click(sender, EventArgs.Empty);  // double-click = book shortcut
        }

        // ---- Data helpers ----

        private void LoadFilters()
        {
            try
            {
                cmbUni.Items.Clear();
                cmbType.Items.Clear();
                cmbUni.Items.Add("(All)");
                cmbType.Items.Add("(All)");

                using (var cn = DB.Open())
                {
                    // Universities
                    using (var cmd = new SqlCommand(@"
                SELECT DISTINCT university
                FROM facilities
                WHERE university IS NOT NULL
                  AND LTRIM(RTRIM(university)) <> ''
                ORDER BY university;", cn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var val = rdr.GetString(0).Trim();
                            if (val.Length > 0) cmbUni.Items.Add(val);
                        }
                    }

                    // Types
                    using (var cmd = new SqlCommand(@"
                SELECT DISTINCT type
                FROM facilities
                WHERE type IS NOT NULL
                  AND LTRIM(RTRIM(type)) <> ''
                ORDER BY type;", cn))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var val = rdr.GetString(0).Trim();
                            if (val.Length > 0) cmbType.Items.Add(val);
                        }
                    }
                }

                // Safe defaults
                if (cmbUni.Items.Count == 0) cmbUni.Items.Add("(All)");
                if (cmbType.Items.Count == 0) cmbType.Items.Add("(All)");
                cmbUni.SelectedIndex = 0;
                cmbType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load filters: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads the facilities table, optionally filtering by university/type.
        /// Uses your database schema: facilities(facilityID, facilityName, type, rate, university, details, location)
        /// </summary>
        private void LoadFacilities(string university, string type)
        {
            try
            {
                using (var cn = DB.Open())
                using (var cmd = new SqlCommand(@"
            SELECT  facilityID,
                    facilityName,
                    type,
                    rate,
                    university,
                    location,
                    details
            FROM facilities
            WHERE (@u IS NULL OR university = @u)
              AND (@t IS NULL OR type = @t)
            ORDER BY facilityName;", cn))
                {
                    cmd.Parameters.AddWithValue("@u",
                        string.IsNullOrEmpty(university) || string.Equals(university, "(All)", StringComparison.OrdinalIgnoreCase)
                            ? (object)DBNull.Value
                            : university);

                    cmd.Parameters.AddWithValue("@t",
                        string.IsNullOrEmpty(type) || string.Equals(type, "(All)", StringComparison.OrdinalIgnoreCase)
                            ? (object)DBNull.Value
                            : type);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var table = new DataTable();
                        da.Fill(table);
                        dgvFacilities.DataSource = table;

                        SetupColumns(); // 👈 now headers are nice
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load facilities: " + ex.Message);
            }
        }


        private void SetupColumns()
        {
            if (dgvFacilities.Columns.Count > 0)
            {
                // Hide facilityID column
                if (dgvFacilities.Columns.Contains("facilityID"))
                    dgvFacilities.Columns["facilityID"].Visible = false;

                // Set column headers
                if (dgvFacilities.Columns.Contains("facilityName"))
                    dgvFacilities.Columns["facilityName"].HeaderText = "Facility Name";

                if (dgvFacilities.Columns.Contains("type"))
                    dgvFacilities.Columns["type"].HeaderText = "Type";

                if (dgvFacilities.Columns.Contains("rate"))
                    dgvFacilities.Columns["rate"].HeaderText = "Rate (RM)";

                if (dgvFacilities.Columns.Contains("university"))
                    dgvFacilities.Columns["university"].HeaderText = "University";

                if (dgvFacilities.Columns.Contains("details"))
                    dgvFacilities.Columns["details"].HeaderText = "Details";

                if (dgvFacilities.Columns.Contains("location"))
                    dgvFacilities.Columns["location"].HeaderText = "Location";
            }
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblsearch_Click(object sender, EventArgs e)
        {
            lblsearch.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblsearch.ForeColor = Color.DarkSlateBlue;
        }
    }
}
