using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;                 // FirstOrDefault
using System.Windows.Forms;

namespace Maintainance
{
    // ==================== FORM MUST BE FIRST IN FILE ====================
    public partial class SupplyRequestForm : UserControl
    {
        private readonly SupplyRequestRepository _repo;
        private int? _selectedId = null;

        // matches your seed data
        private int CurrentStaffId;
        private reciption2.Form1 _parentForm;

        public SupplyRequestForm(reciption2.Form1 parentForm, int currentStaffId)
        {
            InitializeComponent();
            _parentForm = parentForm;
            currentStaffId = CurrentStaffId;

            _repo = new SupplyRequestRepository();

            // editor combo for Status (only field stored in DB)
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new[] { "pending", "approved", "rejected" });
            cboStatus.SelectedItem = "pending";

            btnAdd.Click += (s, e) => AddRequest();
            btnUpdate.Click += (s, e) => UpdateRequest();
            btnDelete.Click += (s, e) => DeleteRequest();
            btnDashboard.Click += (s, e) =>
            {
                _parentForm.LoadPage(new MaintainanceDashboard(_parentForm, CurrentStaffId));
            };

            // be flexible about the clear button's name
            var clearBtn =
                _parentForm.Controls.Find("btnClear", true).FirstOrDefault() as Button ??
                _parentForm.Controls.Find("btnReset", true).FirstOrDefault() as Button ??
                _parentForm.Controls.Find("btnClearEditor", true).FirstOrDefault() as Button;

            if (clearBtn != null)
                clearBtn.Click += (s, e) => ClearEditor();

            dgvRequests.SelectionChanged += (s, e) => LoadEditorFromSelection();

            // If the Designer also wires SupplyRequestForm_Load, this is harmless;
            // otherwise it ensures we load on show.
            _parentForm.Load += SupplyRequestForm_Load;
        }

        // ---- Load handler expected by Designer ----
        private void SupplyRequestForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        // ---------- CRUD ----------
        private void AddRequest()
        {
            string msg;
            if (!ValidateEditor(out msg)) { MessageBox.Show(msg); return; }

            var r = ReadEditor();
            r.MaintenanceStaffID = CurrentStaffId;

            var id = _repo.Insert(r);
            _selectedId = id;
            LoadGrid(id);
            MessageBox.Show("Request added.");
        }

        private void UpdateRequest()
        {
            if (_selectedId == null) { MessageBox.Show("Select a row to update."); return; }

            string msg;
            if (!ValidateEditor(out msg)) { MessageBox.Show(msg); return; }

            var r = ReadEditor();
            r.RequestId = _selectedId.Value;
            r.MaintenanceStaffID = CurrentStaffId;

            _repo.Update(r);
            LoadGrid(r.RequestId);
            MessageBox.Show("Request updated.");
        }

        private void DeleteRequest()
        {
            if (_selectedId == null) { MessageBox.Show("Select a row to delete."); return; }
            if (MessageBox.Show("Delete this request?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            _repo.Delete(_selectedId.Value);
            _selectedId = null;
            LoadGrid();
            ClearEditor();
            MessageBox.Show("Request deleted.");
        }

        // ---------- Editor helpers ----------
        private bool ValidateEditor(out string message)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            { message = "Item is required."; return false; }

            int q;
            if (!int.TryParse(txtQuantity.Text.Trim(), out q) || q <= 0)
            { message = "Quantity must be a positive whole number."; return false; }

            if (string.IsNullOrWhiteSpace(cboStatus.Text))
            { message = "Select a status."; return false; }

            message = "";
            return true;
        }

        private SupplyRequest ReadEditor()
        {
            return new SupplyRequest
            {
                ItemName = txtItemName.Text.Trim(),
                Quantity = int.Parse(txtQuantity.Text.Trim()),
                Status = cboStatus.Text.Trim()
            };
        }

        private void ClearEditor()
        {
            _selectedId = null;
            txtItemName.Clear();
            txtQuantity.Text = "1";
            cboStatus.SelectedItem = "pending";
            dgvRequests.ClearSelection();
        }

        // ---------- Grid (no external filter controls) ----------
        private void LoadGrid(int? selectId = null)
        {
            var dt = _repo.QueryByStaff(CurrentStaffId);
            dgvRequests.DataSource = dt;

            if (dgvRequests.Columns.Contains("RequestId"))
                dgvRequests.Columns["RequestId"].HeaderText = "ID";
            if (dgvRequests.Columns.Contains("ItemName"))
                dgvRequests.Columns["ItemName"].HeaderText = "Item";
            if (dgvRequests.Columns.Contains("Quantity"))
                dgvRequests.Columns["Quantity"].HeaderText = "Qty";
            if (dgvRequests.Columns.Contains("Status"))
                dgvRequests.Columns["Status"].HeaderText = "Status";

            if (selectId.HasValue) SelectRowById(selectId.Value);
        }

        private void SelectRowById(int id)
        {
            foreach (DataGridViewRow row in dgvRequests.Rows)
            {
                var drv = row.DataBoundItem as DataRowView;
                if (drv != null && drv.Row.Field<int>("RequestId") == id)
                {
                    row.Selected = true;
                    if (row.Index >= 0)
                        dgvRequests.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void LoadEditorFromSelection()
        {
            var drv = (dgvRequests.CurrentRow != null) ? dgvRequests.CurrentRow.DataBoundItem as DataRowView : null;
            if (drv == null) { _selectedId = null; return; }

            var r = drv.Row;
            _selectedId = r.Field<int>("RequestId");
            txtItemName.Text = r.Field<string>("ItemName");
            txtQuantity.Text = r.Field<int>("Quantity").ToString();
            cboStatus.SelectedItem = r.Field<string>("Status");
        }
    }

    // ==================== SIMPLE TYPES BELOW ====================

    public sealed class SupplyRequest
    {
        public int RequestId { get; set; }
        public int MaintenanceStaffID { get; set; }
        public string ItemName { get; set; } = "";
        public int Quantity { get; set; }
        public string Status { get; set; } = "pending";
    }

    public sealed class SupplyRequestRepository
    {
        private readonly string _cs;

        public SupplyRequestRepository()
        {
            // Try ARFMS first, then CS, then a safe local fallback
            string cs = null;

            var a = ConfigurationManager.ConnectionStrings["ARFMS"];
            if (a != null && !string.IsNullOrWhiteSpace(a.ConnectionString))
                cs = a.ConnectionString;

            if (string.IsNullOrWhiteSpace(cs))
            {
                var c = ConfigurationManager.ConnectionStrings["CS"];
                if (c != null && !string.IsNullOrWhiteSpace(c.ConnectionString))
                    cs = c.ConnectionString;
            }

            if (string.IsNullOrWhiteSpace(cs))
                cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ARFMS;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5";

            _cs = cs;
        }

        public int Insert(SupplyRequest r)
        {
            const string sql = @"
INSERT INTO dbo.Supply_request (MaintenanceStaffID, ItemName, Quantity, Status)
VALUES (@msid, @item, @qty, @status);
SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@msid", r.MaintenanceStaffID);
                cmd.Parameters.AddWithValue("@item", r.ItemName);
                cmd.Parameters.AddWithValue("@qty", r.Quantity);
                cmd.Parameters.AddWithValue("@status", r.Status);
                con.Open();
                object id = cmd.ExecuteScalar();
                return Convert.ToInt32(id);
            }
        }

        public void Update(SupplyRequest r)
        {
            const string sql = @"
UPDATE dbo.Supply_request
SET ItemName=@item, Quantity=@qty, Status=@status
WHERE SupplyRequestID=@id;";

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@item", r.ItemName);
                cmd.Parameters.AddWithValue("@qty", r.Quantity);
                cmd.Parameters.AddWithValue("@status", r.Status);
                cmd.Parameters.AddWithValue("@id", r.RequestId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Supply_request WHERE SupplyRequestID=@id;", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // No filter controls: just show this staff member's requests
        public DataTable QueryByStaff(int maintenanceStaffId)
        {
            const string sql = @"
SELECT 
  SupplyRequestID AS RequestId,
  MaintenanceStaffID,
  ItemName,
  Quantity,
  Status
FROM dbo.Supply_request
WHERE MaintenanceStaffID = @msid
ORDER BY SupplyRequestID DESC;";

            using (var con = new SqlConnection(_cs))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@msid", maintenanceStaffId);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}




