using System;
using System.Data;
using System.Data.SqlClient;   // keep this; works fine for assignment
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Maintainance
{
    public partial class MyScheduleForm : UserControl
    {
        // connection string + who is the logged-in maintenance user
        private readonly string cs = @"Server=.;Database=ARFMS;Trusted_Connection=True;";
        private reciption2.Form1 _parentPage;
        private readonly int currentStaffId;

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // left empty on purpose
        }



        private void MyScheduleForm_Load(object sender, EventArgs e)
        {
            // Left empty since LoadSchedule is already called elsewhere
        }


        public MyScheduleForm(reciption2.Form1 parentPage, int staffid)
        {
            InitializeComponent();
            _parentPage = parentPage;
            currentStaffId = staffid;


            dtFrom.Value = new DateTime(2025, 8, 10);
            dtTo.Value = new DateTime(2025, 8, 25);
            cboStatus.SelectedIndex = 0; // All


            // one-time UI polish + defaults
            StyleGrid();
            ResetFilters();

            // Status values that exist in your DB
            if (cboStatus.Items.Count == 0)
                cboStatus.Items.AddRange(new[] { "All", "pending", "complete", "cancelled" });
            cboStatus.SelectedIndex = 0;

            // events
            btnFilter.Click += (s, e) => LoadSchedule();
            btnClear.Click += (s, e) => { ResetFilters(); LoadSchedule(); };

            dgvSchedule.CellDoubleClick += dgvSchedule_CellDoubleClick;
            dgvSchedule.CellFormatting += dgvSchedule_CellFormatting;

            // Pressing Enter triggers the Filter button
            _parentPage.AcceptButton = btnFilter;

            // initial load when form shows
            _parentPage.Load += (s, e) => LoadSchedule();
        }

        // ---- UI helpers ----
        private void StyleGrid()
        {
            var g = dgvSchedule;

            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // nicer look
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False; // avoid "Task / ID"
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // If you created columns in Designer, ensure DataPropertyName values are set to:
            // TaskID, Facility, ScheduledAt, Status, Summary
        }

        private void ResetFilters()
        {
            dtFrom.Value = DateTime.Today.AddDays(-7);
            dtTo.Value = DateTime.Today.AddDays(7);
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0; // "All"
        }

        // ---- main data loader ----
        private void LoadSchedule()
        {
            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date.AddDays(1).AddTicks(-1); // inclusive end-of-day
            string status = string.IsNullOrWhiteSpace(cboStatus.Text) ? "All" : cboStatus.Text;

            string sql = @"
SELECT
    s.ID                AS TaskID,
    f.facilityName      AS Facility,
    s.scheduleDateTime  AS ScheduledAt,
    s.status            AS Status,
    f.details           AS Summary
FROM staffSchedule s
JOIN facilities f ON s.facilityID = f.facilityID
WHERE s.userID = @sid
  AND s.scheduleDateTime BETWEEN @from AND @to
  AND (@status = 'All' OR s.status = @status)
ORDER BY s.scheduleDateTime;";

            try
            {
                using (var con = new SqlConnection(cs))
                using (var da = new SqlDataAdapter(sql, con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@sid", currentStaffId);
                    da.SelectCommand.Parameters.AddWithValue("@from", from);
                    da.SelectCommand.Parameters.AddWithValue("@to", to);
                    da.SelectCommand.Parameters.AddWithValue("@status", status);

                    var dt = new DataTable();
                    da.Fill(dt);

                    // bind to grid
                    dgvSchedule.AutoGenerateColumns = false; // we defined columns in Designer
                    dgvSchedule.DataSource = dt;
                }

                UpdateStatusStrip();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load schedule:\n" + ex.Message,
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- bottom status text (optional) ----
        private void UpdateStatusStrip()
        {
            // Only if you added a ToolStripStatusLabel named lblStatus
            if (_parentPage.Controls.Find("lblStatus", true).Length == 0) return;

            int count = (dgvSchedule.DataSource as DataTable)?.Rows.Count ?? 0;
            lblStatus.Text = count == 0 ? "No tasks" : $"{count} task(s) loaded";
        }

        private void dgvSchedule_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var col = dgvSchedule.Columns[e.ColumnIndex];
            if (col == null) return;

            // match on bound column name
            bool isStatusColumn =
                string.Equals(col.DataPropertyName, "Status", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(col.Name, "Status", StringComparison.OrdinalIgnoreCase);

            if (!isStatusColumn || e.Value == null) return;

            string status = e.Value?.ToString()?.Trim().ToLowerInvariant() ?? string.Empty;


            if (status == "pending")
                e.CellStyle!.BackColor = Color.FromArgb(255, 250, 200);   // yellow
            else if (status == "complete")
                e.CellStyle!.BackColor = Color.FromArgb(210, 255, 210);   // green
            else if (status == "cancelled")
                e.CellStyle!.BackColor = Color.FromArgb(255, 210, 210);   // red

            e.CellStyle!.ForeColor = Color.Black;

        }


        private void dgvSchedule_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // skip header

            var drv = dgvSchedule.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;
            var r = drv.Row;

            string details =
                $"Task ID:      {r["TaskID"]}\n" +
                $"Facility:     {r["Facility"]}\n" +
                $"Scheduled At: {Convert.ToDateTime(r["ScheduledAt"]).ToString("f")}\n" +
                $"Status:       {r["Status"]}\n" +
                $"Summary:      {r["Summary"]}";

            MessageBox.Show(details, "Task Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new MaintainanceDashboard(_parentPage, currentStaffId));

        }
    }

}

