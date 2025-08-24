using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Maintainance
{
    public partial class MaintenanceTasksForm : UserControl
    {
        private reciption2.Form1 _parentPage;

        // Connection string with safe fallback
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        private readonly int _currentUserId;     // logged-in maintenance user's userID
        private readonly DataTable _tasks = new DataTable();

        // ---- Search placeholder (single definition) ----
        private const string SearchPlaceholder = "Search. . ."; // matches your UI
        private bool _searchIsPlaceholder = true;

        // Debounced reload for search typing
        private System.Windows.Forms.Timer _searchTimer;

        public MaintenanceTasksForm(reciption2.Form1 parentPage, int currentUserId)
        {
            InitializeComponent();
            _parentPage = parentPage;
            _currentUserId = currentUserId;

            // search placeholder setup
            SetupSearchPlaceholder();

            // DB prep & debug title
            EnsureSchema();
            BumpTitleWithDebug();
            DebugWhereAmI();

            // Make sure the Dashboard button is clickable
            btnDashboard.Visible = true;
            btnDashboard.Enabled = true;
            btnDashboard.BringToFront();

            WireEvents();
            InitDefaults();
            ConfigureGrid();
            ConfigureStatusCombos();
            LoadTasks();
        }

        // Designer expects this because it wires: Load += MaintenanceTasksForm_Load;
        private void MaintenanceTasksForm_Load(object sender, EventArgs e) { /* no-op */ }

        // ---------------- Events & UI wiring ----------------
        private void WireEvents()
        {
            btnDashboard.Click += btnDashboard_Click;

            btnRefresh.Click += (s, e) => LoadTasks();
            txtSearch.TextChanged += (s, e) => DelayedReload();
            cboStatusFilter.SelectedIndexChanged += (s, e) => LoadTasks();
            dtFrom.ValueChanged += (s, e) => LoadTasks();
            dtTo.ValueChanged += (s, e) => LoadTasks();
            dgvTasks.SelectionChanged += (s, e) => PushRowToEditor();
            btnSave.Click += (s, e) => SaveCurrentRow();
            btnMarkInProgress.Click += (s, e) => { cboStatus.SelectedItem = "InProgress"; SaveCurrentRow(); };
            btnMarkDone.Click += (s, e) => { cboStatus.SelectedItem = "Completed"; SaveCurrentRow(); };

            _parentPage.KeyPreview = true;
            _parentPage.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S) { SaveCurrentRow(); e.SuppressKeyPress = true; }
                if (e.Control && e.KeyCode == Keys.I) { cboStatus.SelectedItem = "InProgress"; SaveCurrentRow(); e.SuppressKeyPress = true; }
                if (e.Control && e.KeyCode == Keys.D) { cboStatus.SelectedItem = "Completed"; SaveCurrentRow(); e.SuppressKeyPress = true; }
            };
        }

        private void InitDefaults()
        {
            dtFrom.Value = DateTime.Today.AddDays(-30);
            dtTo.Value = DateTime.Today;

            cboStatusFilter.Items.Clear();
            cboStatusFilter.Items.AddRange(new object[]
            { "All", "waiting", "accept", "denied", "New", "Assigned", "InProgress", "OnHold", "Completed", "Cancelled" });
            cboStatusFilter.SelectedIndex = 0;
        }

        private void ConfigureStatusCombos()
        {
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[]
            { "waiting", "accept", "denied", "New", "Assigned", "InProgress", "OnHold", "Completed", "Cancelled" });
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
        }

        private void ConfigureGrid()
        {
            // apply column weights after every bind
            dgvTasks.DataBindingComplete += (s, e) => ApplyFillWeights();
            _parentPage.Shown += (s, e) => ApplyFillWeights();

            dgvTasks.ReadOnly = true;
            dgvTasks.MultiSelect = false;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;

            dgvTasks.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvTasks.Rows.Count) return;
                var row = dgvTasks.Rows[e.RowIndex];
                var status = Convert.ToString(row.Cells["status"]?.Value);
                row.DefaultCellStyle.Font = string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)
                    ? new System.Drawing.Font(dgvTasks.Font, System.Drawing.FontStyle.Strikeout)
                    : dgvTasks.Font;
            };
        }

        private SqlConnection Conn() => new SqlConnection(_connStr);

        // Ensure 'notes' and 'updatedAt' exist (safe to run repeatedly)
        private void EnsureSchema()
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
IF COL_LENGTH('dbo.repairRequest','notes') IS NULL
    ALTER TABLE dbo.repairRequest ADD notes NVARCHAR(1000) NULL;
IF COL_LENGTH('dbo.repairRequest','updatedAt') IS NULL
    ALTER TABLE dbo.repairRequest ADD updatedAt DATETIME NULL;";
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------------- Search placeholder (single implementation) ----------------
        private void SetupSearchPlaceholder()
        {
            _searchIsPlaceholder = true;
            txtSearch.ForeColor = System.Drawing.SystemColors.GrayText;
            txtSearch.Text = SearchPlaceholder;

            // ensure we don't double-subscribe
            txtSearch.Enter -= TxtSearch_Enter;
            txtSearch.Leave -= TxtSearch_Leave;
            txtSearch.Enter += TxtSearch_Enter;
            txtSearch.Leave += TxtSearch_Leave;
        }

        private void TxtSearch_Enter(object sender, EventArgs e)
        {
            if (_searchIsPlaceholder)
            {
                _searchIsPlaceholder = false;
                txtSearch.Text = "";
                txtSearch.ForeColor = System.Drawing.SystemColors.WindowText;
            }
        }

        private void TxtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                _searchIsPlaceholder = true;
                txtSearch.ForeColor = System.Drawing.SystemColors.GrayText;
                txtSearch.Text = SearchPlaceholder;
            }
        }

        // Return "" when placeholder is active
        private string GetSearchText()
        {
            if (_searchIsPlaceholder || txtSearch.ForeColor == System.Drawing.SystemColors.GrayText)
                return "";
            return (txtSearch.Text ?? "").Trim();
        }

        // ---------------- Data load ----------------
        private void LoadTasks()
        {
            var qText = GetSearchText();

            // If user typed something, do NOT use fallbacks
            if (!string.IsNullOrEmpty(qText))
            {
                if (TryFillTasksFiltered())
                {
                    SetSubtitle($"search: \"{qText}\"");
                }
                else
                {
                    SetSubtitle($"no results for \"{qText}\" with current filters");
                    _tasks.Clear();
                }

                dgvTasks.DataSource = _tasks;
                FormatGridHeaders();
                ApplyFillWeights();
                PushRowToEditor();
                return;
            }

            // Otherwise, try filtered first, then fallbacks
            if (TryFillTasksFiltered())
            {
                SetSubtitle("");
                dgvTasks.DataSource = _tasks;
                FormatGridHeaders();
                ApplyFillWeights();
                PushRowToEditor();
                return;
            }

            if (TryFillLatestForStaff())
            {
                SetSubtitle("no matches for current filters; showing latest for you");
                dgvTasks.DataSource = _tasks;
                FormatGridHeaders();
                ApplyFillWeights();
                PushRowToEditor();
                return;
            }

            if (TryFillLatestAny())
            {
                SetSubtitle("no tasks for this staff; showing latest across all");
                dgvTasks.DataSource = _tasks;
                FormatGridHeaders();
                ApplyFillWeights();
                PushRowToEditor();
                return;
            }

            SetSubtitle("database has no repair requests yet");
            _tasks.Clear();
            dgvTasks.DataSource = _tasks;
            FormatGridHeaders();
            ApplyFillWeights();
            PushRowToEditor();
        }

        private void SetSubtitle(string msg)
        {
            var baseTitle = $"Maintenance Tasks – Staff #{_currentUserId}";
            _parentPage.Text = string.IsNullOrWhiteSpace(msg) ? baseTitle : $"{baseTitle}  —  {msg}";
        }

        private void FormatGridHeaders()
        {
            if (dgvTasks.Columns.Count == 0) return;
            var cols = dgvTasks.Columns;
            if (cols["requestID"] != null) cols["requestID"].HeaderText = "ID";
            if (cols["requestDate"] != null) cols["requestDate"].HeaderText = "Requested";
            if (cols["status"] != null) cols["status"].HeaderText = "Status";
            if (cols["notes"] != null) cols["notes"].HeaderText = "Notes";
            if (cols["requester"] != null) cols["requester"].HeaderText = "Requester";
        }

        // Fill with exact UI filters
        private bool TryFillTasksFiltered()
        {
            using (var con = Conn())
            using (var cmd = con.CreateCommand())
            using (var da = new SqlDataAdapter(cmd))
            {
                var fromDate = dtFrom.Value.Date;
                var toDate = dtTo.Value.Date;
                var status = cboStatusFilter.Text ?? "All";
                var q = GetSearchText();

                cmd.CommandText = @"
SELECT rr.requestID, rr.requestDate, rr.status,
       ISNULL(rr.notes,'')   AS notes,
       ISNULL(u.username,'') AS requester
FROM dbo.repairRequest rr
LEFT JOIN dbo.users u ON u.userID = rr.requesterID
WHERE rr.maintenanceStaffID = @uid
  AND rr.requestDate >= @fromDate
  AND rr.requestDate <  DATEADD(day, 1, @toDate)
  AND (@status = 'All' OR rr.status = @status)
  AND (
        @q = '' OR
        u.username LIKE @qLike OR
        rr.notes    LIKE @qLike OR
        rr.status   LIKE @qLike OR
        CAST(rr.requestID AS NVARCHAR(20)) = @q
      )
ORDER BY rr.requestDate DESC, rr.requestID DESC;";

                cmd.Parameters.AddWithValue("@uid", _currentUserId);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@q", q);
                cmd.Parameters.Add("@qLike", SqlDbType.NVarChar, 200).Value = "%" + q + "%";

                _tasks.Clear();
                da.Fill(_tasks);
                return _tasks.Rows.Count > 0;
            }
        }

        // If no rows, latest 200 for this staff
        private bool TryFillLatestForStaff()
        {
            using (var con = Conn())
            using (var cmd = con.CreateCommand())
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandText = @"
SELECT TOP (200) rr.requestID, rr.requestDate, rr.status,
       ISNULL(rr.notes,'') AS notes,
       ISNULL(u.username,'') AS requester
FROM dbo.repairRequest rr
LEFT JOIN dbo.users u ON u.userID = rr.requesterID
WHERE rr.maintenanceStaffID = @uid
ORDER BY rr.requestDate DESC, rr.requestID DESC;";

                cmd.Parameters.AddWithValue("@uid", _currentUserId);

                _tasks.Clear();
                da.Fill(_tasks);
                return _tasks.Rows.Count > 0;
            }
        }

        // If still no rows, latest 200 across all staff
        private bool TryFillLatestAny()
        {
            using (var con = Conn())
            using (var cmd = con.CreateCommand())
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandText = @"
SELECT TOP (200) rr.requestID, rr.requestDate, rr.status,
       ISNULL(rr.notes,'') AS notes,
       ISNULL(u.username,'') AS requester
FROM dbo.repairRequest rr
LEFT JOIN dbo.users u ON u.userID = rr.requesterID
ORDER BY rr.requestDate DESC, rr.requestID DESC;";

                _tasks.Clear();
                da.Fill(_tasks);
                return _tasks.Rows.Count > 0;
            }
        }

        // ---------------- Grid cosmetics ----------------
        private void ApplyFillWeights()
        {
            if (dgvTasks == null || dgvTasks.IsDisposed) return;
            if (!dgvTasks.IsHandleCreated) return;

            // Ensure Fill mode (otherwise FillWeight has no effect)
            if (dgvTasks.AutoSizeColumnsMode != DataGridViewAutoSizeColumnsMode.Fill)
                dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var cols = dgvTasks.Columns;
            if (cols == null || cols.Count == 0) return;

            void W(string name, int weight, int min = 0)
            {
                if (!cols.Contains(name)) return;
                var col = cols[name];
                if (col == null) return;
                try { col.FillWeight = weight; } catch { }
                if (min > 0) try { col.MinimumWidth = min; } catch { }
            }

            W("requestID", 70, 60);
            W("requestDate", 120, 110);
            W("status", 110, 100);
            W("requester", 120, 100);
            W("notes", 300, 200);

            dgvTasks.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        // ---------------- Editor & save ----------------
        private int? SelectedRequestId()
        {
            if (dgvTasks.CurrentRow == null || dgvTasks.CurrentRow.DataBoundItem == null) return null;
            var view = (DataRowView)dgvTasks.CurrentRow.DataBoundItem;
            return view.Row.Field<int?>("requestID");
        }

        private void PushRowToEditor()
        {
            var id = SelectedRequestId();
            if (id == null) { txtNotes.Clear(); return; }

            var view = (DataRowView)dgvTasks.CurrentRow.DataBoundItem;
            var row = view.Row;

            var status = row.Field<string>("status") ?? "waiting";
            if (cboStatus.Items.Contains(status)) cboStatus.SelectedItem = status;
            else if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;

            txtNotes.Text = row.Table.Columns.Contains("notes")
                ? (row.Field<string>("notes") ?? "")
                : "";
        }

        private void SaveCurrentRow()
        {
            var id = SelectedRequestId();
            if (id == null)
            {
                MessageBox.Show("Select a task first.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var con = Conn())
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE dbo.repairRequest
   SET status    = @status,
       notes     = @notes,
       updatedAt = GETDATE()
 WHERE requestID = @id;";

                cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text?.Trim() ?? "");
                cmd.Parameters.AddWithValue("@id", id.Value);

                con.Open();
                var n = cmd.ExecuteNonQuery();
                if (n > 0)
                {
                    var view = (DataRowView)dgvTasks.CurrentRow.DataBoundItem;
                    var row = view.Row;
                    row["status"] = cboStatus.Text;
                    row["notes"] = txtNotes.Text?.Trim() ?? "";
                    row.AcceptChanges();
                }
            }
        }

        // Debounced reload for search typing (WinForms UI timer)
        private void DelayedReload()
        {
            if (_searchTimer == null)
            {
                _searchTimer = new System.Windows.Forms.Timer { Interval = 300 };
                _searchTimer.Tick += (s, e) =>
                {
                    _searchTimer.Stop();
                    LoadTasks();
                };
            }
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        // ---------------- Dashboard nav ----------------
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            _parentPage.LoadPage(new MaintainanceDashboard(_parentPage, _currentUserId));
        }

        // ---------------- Debug helpers ----------------
        private void BumpTitleWithDebug()
        {
            _parentPage.Text = $"Maintenance Tasks – Staff #{_currentUserId}  |  {DateTime.Now:t}";
        }

        private void DebugWhereAmI()
        {
            try
            {
                using (var c = Conn())
                using (var cmd = new SqlCommand("SELECT @@SERVERNAME, DB_NAME()", c))
                {
                    c.Open();
                    using var r = cmd.ExecuteReader();
                    if (r.Read())
                    {
                        var srv = r.GetString(0);
                        var db = r.GetString(1);
                        Console.WriteLine($"[DB] Server={srv}, Database={db}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[DB] DebugWhereAmI failed: " + ex.Message);
            }
        }
    }
}



