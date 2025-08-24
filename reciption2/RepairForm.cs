using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Maintainance
{
    public partial class RepairForm : UserControl
    {
        private readonly string _cs = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        private reciption2.Form1 _parentPage;
        private int CurrentStaffId;
        private int? _selectedId = null;



        public RepairForm(reciption2.Form1 parentPage, int StaffID)
        {
            InitializeComponent();
            _parentPage = parentPage;
            CurrentStaffId = StaffID;

            EnsureAllControlsVisible();
            ConfigureGridAnchoring();

            _parentPage.Load += RepairForm_Load;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnDashboard.Click += btnDashboard_Click;

            btnRefresh.Click += (s, e) => LoadGrid();
            dgvRepairs.CellClick += dgvRepairs_CellClick;

            cboFilterStatus.SelectedIndexChanged += (s, e) => LoadGrid();
            dtFrom.ValueChanged += (s, e) => LoadGrid();
            dtTo.ValueChanged += (s, e) => LoadGrid();
            txtSearch.TextChanged += (s, e) => LoadGrid();

            // NEW: refresh grid when Assigned-To filter changes
            cboFilterAssignedTo.SelectedIndexChanged += (s, e) => LoadGrid();
        }

        // ---------------- Layout ----------------

        private void EnsureAllControlsVisible()
        {
            Control[] left = {
                lblRequester, cboRequester,
                lblIssue, txtIssue,
                lblPriority, cboPriority,
                lblRequestDate, dtRequestDate,
                label1, dtNeededBy,
                lblStatus, cboStatus,
                label3, cboAssignedTo,
                lblNotes, txtNotes
            };

            foreach (var c in left)
            {
                if (c == null) continue;
                c.Visible = true;
                c.Enabled = true;
                c.BringToFront();
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            Control[] filter = {
                lblFrom, dtFrom, lblTo, dtTo,
                lblFStatus, cboFilterStatus,
                lblFAssigned, cboFilterAssignedTo,
                txtSearch, btnRefresh
            };

            foreach (var c in filter)
            {
                if (c == null) continue;
                c.Visible = true;
                c.Enabled = true;
                c.BringToFront();
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
        }

        private void ConfigureGridAnchoring()
        {
            if (dgvRepairs == null) return;

            dgvRepairs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvRepairs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairs.RowHeadersVisible = false;
            dgvRepairs.AllowUserToResizeRows = false;
            dgvRepairs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairs.MultiSelect = false;

            dgvRepairs.SendToBack();
        }

        // ---------------- Load ----------------

        private void RepairForm_Load(object sender, EventArgs e)
        {
            try
            {
                lblRequester.Text = "Requester:";
                lblRequestDate.Text = "Request Date:";

                cboStatus.Items.Clear();
                cboStatus.Items.AddRange(new[] { "waiting", "accept", "denied" });
                if (cboStatus.SelectedIndex < 0) cboStatus.SelectedIndex = 0;

                LoadRequesters();
                LoadStaffCombos(); // <-- populate Assigned-To combos

                if (dtRequestDate != null)
                    dtRequestDate.Value = DateTime.Today;

                cboFilterStatus.Items.Clear();
                cboFilterStatus.Items.AddRange(new[] { "All", "waiting", "accept", "denied" });
                cboFilterStatus.SelectedIndex = 0;

                dtFrom.Value = DateTime.Today.AddDays(-30);
                dtTo.Value = DateTime.Today;

                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to initialize form:\n" + ex.Message,
                    "ARFMS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Data helpers ----------------

        private void LoadRequesters()
        {
            try
            {
                using var cn = new SqlConnection(_cs);
                using var da = new SqlDataAdapter(
                    "SELECT userID, username FROM dbo.users ORDER BY username;", cn);

                var dt = new DataTable();
                da.Fill(dt);

                cboRequester.DropDownStyle = ComboBoxStyle.DropDownList;
                cboRequester.DataSource = dt;
                cboRequester.DisplayMember = "username";
                cboRequester.ValueMember = "userID";
                cboRequester.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load requesters:\n" + ex.Message,
                    "ARFMS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NEW: populate Assigned-To (left editor + right filter) from users (role = Maintenance)
        private void LoadStaffCombos()
        {
            try
            {
                using var cn = new SqlConnection(_cs);
                using var da = new SqlDataAdapter(
                    "SELECT userID, username FROM dbo.users WHERE role='Maintenance' ORDER BY username;", cn);

                var staff = new DataTable();
                da.Fill(staff);

                // Left editor
                if (cboAssignedTo != null)
                {
                    cboAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
                    cboAssignedTo.DataSource = staff.Copy();
                    cboAssignedTo.DisplayMember = "username";
                    cboAssignedTo.ValueMember = "userID";
                    cboAssignedTo.SelectedIndex = -1;
                }

                // Right filter + "All"
                if (cboFilterAssignedTo != null)
                {
                    var staffFilter = staff.Copy();
                    var allRow = staffFilter.NewRow();
                    allRow["userID"] = DBNull.Value;
                    allRow["username"] = "All";
                    staffFilter.Rows.InsertAt(allRow, 0);

                    cboFilterAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
                    cboFilterAssignedTo.DataSource = staffFilter;
                    cboFilterAssignedTo.DisplayMember = "username";
                    cboFilterAssignedTo.ValueMember = "userID";
                    cboFilterAssignedTo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load staff:\n" + ex.Message,
                    "ARFMS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid()
        {
            try
            {
                DateTime? from = dtFrom.Value.Date;
                DateTime? to = dtTo.Value.Date;
                string status = cboFilterStatus.SelectedItem?.ToString() ?? "All";
                string search = txtSearch.Text?.Trim();

                // NEW: read Assigned-To filter (nullable int)
                int? assignedId = null;
                if (cboFilterAssignedTo?.SelectedIndex > 0 && cboFilterAssignedTo.SelectedValue != null)
                    assignedId = Convert.ToInt32(cboFilterAssignedTo.SelectedValue);

                var sql = @"
SELECT r.requestID,
       r.requestDate,
       r.status,
       r.maintenanceStaffID,              -- keep for editor sync (hidden)
       ur.username AS requesterName,
       um.username AS maintenanceStaffName
FROM dbo.repairRequest r
LEFT JOIN dbo.users ur ON ur.userID = r.requesterID
LEFT JOIN dbo.users um ON um.userID = r.maintenanceStaffID
WHERE 1=1";
                var cmd = new SqlCommand();

                if (from.HasValue) { sql += " AND r.requestDate >= @from"; cmd.Parameters.AddWithValue("@from", from.Value.Date); }
                if (to.HasValue) { sql += " AND r.requestDate <  @to"; cmd.Parameters.AddWithValue("@to", to.Value.Date.AddDays(1)); }
                if (!string.IsNullOrWhiteSpace(status) && status != "All")
                { sql += " AND r.status = @status"; cmd.Parameters.AddWithValue("@status", status); }
                if (!string.IsNullOrWhiteSpace(search))
                { sql += " AND (ur.username LIKE @q OR um.username LIKE @q)"; cmd.Parameters.AddWithValue("@q", "%" + search + "%"); }

                // NEW: apply Assigned-To filter
                if (assignedId.HasValue)
                {
                    sql += " AND r.maintenanceStaffID = @ms";
                    cmd.Parameters.AddWithValue("@ms", assignedId.Value);
                }

                sql += " ORDER BY r.requestDate DESC, r.requestID DESC;";

                using var cn = new SqlConnection(_cs);
                cmd.CommandText = sql;
                cmd.Connection = cn;

                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvRepairs.DataSource = dt;

                if (dgvRepairs.Columns.Contains("requestID")) dgvRepairs.Columns["requestID"].HeaderText = "ID";
                if (dgvRepairs.Columns.Contains("requestDate")) dgvRepairs.Columns["requestDate"].HeaderText = "Request Date";
                if (dgvRepairs.Columns.Contains("status")) dgvRepairs.Columns["status"].HeaderText = "Status";
                if (dgvRepairs.Columns.Contains("requesterName")) dgvRepairs.Columns["requesterName"].HeaderText = "Requester";
                if (dgvRepairs.Columns.Contains("maintenanceStaffName")) dgvRepairs.Columns["maintenanceStaffName"].HeaderText = "Assigned To";

                // hide the raw ID from users
                if (dgvRepairs.Columns.Contains("maintenanceStaffID"))
                    dgvRepairs.Columns["maintenanceStaffID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load grid:\n" + ex.Message,
                    "ARFMS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private (int requesterId, DateTime requestDate, string status)? ReadEditor()
        {
            if (cboRequester.SelectedValue == null)
            {
                MessageBox.Show("Please select a requester.");
                return null;
            }

            int requesterId = (int)cboRequester.SelectedValue;
            DateTime requestDate = dtRequestDate.Value.Date;
            string status = cboStatus.SelectedItem?.ToString() ?? "waiting";

            // OPTIONAL: force user to pick Assigned-To instead of fallback
            // if (cboAssignedTo.SelectedValue == null) { MessageBox.Show("Pick an 'Assigned To' staff."); return null; }

            return (requesterId, requestDate, status);
        }

        private void PushRowToEditor(DataGridViewRow row)
        {
            if (row == null) return;

            var requesterName = row.Cells["requesterName"]?.Value?.ToString() ?? string.Empty;
            if (!string.IsNullOrEmpty(requesterName))
            {
                for (int i = 0; i < cboRequester.Items.Count; i++)
                {
                    if (cboRequester.Items[i] is DataRowView drv &&
                        string.Equals(drv["username"]?.ToString(), requesterName, StringComparison.OrdinalIgnoreCase))
                    {
                        cboRequester.SelectedIndex = i;
                        break;
                    }
                }
            }

            if (DateTime.TryParse(row.Cells["requestDate"]?.Value?.ToString(), out var d))
                dtRequestDate.Value = d;

            var st = row.Cells["status"]?.Value?.ToString();
            if (!string.IsNullOrWhiteSpace(st)) cboStatus.SelectedItem = st;

            // NEW: set Assigned-To by ID (exact), fallback to name
            if (row.Cells["maintenanceStaffID"]?.Value != null &&
                int.TryParse(row.Cells["maintenanceStaffID"].Value.ToString(), out var msId))
            {
                cboAssignedTo.SelectedValue = msId;
            }
            else
            {
                var msName = row.Cells["maintenanceStaffName"]?.Value?.ToString();
                if (!string.IsNullOrWhiteSpace(msName))
                {
                    for (int i = 0; i < cboAssignedTo.Items.Count; i++)
                    {
                        if (cboAssignedTo.Items[i] is DataRowView drv &&
                            string.Equals(drv["username"]?.ToString(), msName, StringComparison.OrdinalIgnoreCase))
                        {
                            cboAssignedTo.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        // ---------------- CRUD ----------------

        private int InsertRow(int requesterId, DateTime requestDate, string status)
        {
            // NEW: use editor's Assigned-To; fallback to CurrentStaffId
            int msId = (cboAssignedTo?.SelectedValue is int v) ? v : CurrentStaffId;

            const string sql = @"
INSERT INTO dbo.repairRequest (maintenanceStaffID, requesterID, requestDate, status)
VALUES (@ms, @req, @date, @status);
SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@ms", msId);
            cmd.Parameters.AddWithValue("@req", requesterId);
            cmd.Parameters.AddWithValue("@date", requestDate);
            cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            cn.Open();
            return (int)cmd.ExecuteScalar();
        }

        private void UpdateRow(int id, int requesterId, DateTime requestDate, string status)
        {
            // NEW: use editor's Assigned-To; fallback to CurrentStaffId
            int msId = (cboAssignedTo?.SelectedValue is int v) ? v : CurrentStaffId;

            const string sql = @"
UPDATE dbo.repairRequest
SET requesterID=@req, requestDate=@date, status=@status, maintenanceStaffID=@ms
WHERE requestID=@id;";

            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@req", requesterId);
            cmd.Parameters.AddWithValue("@date", requestDate);
            cmd.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ms", msId);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        private void DeleteRow(int id)
        {
            using var cn = new SqlConnection(_cs);
            using var cmd = new SqlCommand("DELETE FROM dbo.repairRequest WHERE requestID=@id;", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open();
            cmd.ExecuteNonQuery();
        }

        // ---------------- Handlers ----------------

        private void dgvRepairs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRepairs.Rows[e.RowIndex];
            if (row?.Cells["requestID"]?.Value == null) return;

            if (int.TryParse(row.Cells["requestID"].Value.ToString(), out var id))
            {
                _selectedId = id;
                PushRowToEditor(row);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var vals = ReadEditor();
            if (vals == null) return;

            var (requesterId, requestDate, status) = vals.Value;

            try
            {
                _selectedId = InsertRow(requesterId, requestDate, status);
                LoadGrid();
                MessageBox.Show("Repair request added.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed:\n" + ex.Message, "ARFMS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == null) { MessageBox.Show("Select a row first."); return; }

            var vals = ReadEditor();
            if (vals == null) return;

            var (requesterId, requestDate, status) = vals.Value;

            try
            {
                UpdateRow(_selectedId.Value, requesterId, requestDate, status);
                LoadGrid();
                MessageBox.Show("Updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message, "ARFMS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == null) { MessageBox.Show("Select a row first."); return; }

            if (MessageBox.Show("Delete this request?", "Confirm", MessageBoxButtons.YesNo)
                != DialogResult.Yes) return;

            try
            {
                DeleteRow(_selectedId.Value);
                _selectedId = null;
                btnClear_Click(sender, e);
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed:\n" + ex.Message, "ARFMS",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _selectedId = null;
            cboRequester.SelectedIndex = -1;
            dtRequestDate.Value = DateTime.Today;
            cboStatus.SelectedIndex = 0;
            cboAssignedTo.SelectedIndex = -1; // clear Assigned-To
            dgvRepairs.ClearSelection();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new MaintainanceDashboard(_parentPage, CurrentStaffId));
        }
    }
}


