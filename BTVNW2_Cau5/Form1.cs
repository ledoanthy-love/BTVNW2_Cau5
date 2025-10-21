using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVNW2_Cau5
{
    public partial class Form1 : Form
    {

        private ToolStripStatusLabel tsslCount;
        public Form1()
        {
            InitializeComponent();
            toolTip = new ToolTip();
            toolTip.SetToolTip(txtName, "Nhập tên sản phẩm (bắt buộc)");
            toolTip.SetToolTip(cbType, "Chọn loại sản phẩm");
            toolTip.SetToolTip(nudQty, "Nhập số lượng (phải lớn hơn 0)");

            // --- StatusStrip: hiển thị tổng số sản phẩm ---

            statusStrip = new StatusStrip();
            tsslCount = new ToolStripStatusLabel();
            tsslCount.Text = "Tổng sản phẩm: 0";
            statusStrip.Items.Add(tsslCount);
            statusStrip.Dock = DockStyle.Bottom;
            this.Controls.Add(statusStrip);

            // Hook sự kiện để cập nhật số lượng tự động
            dgv.RowsAdded += (s, e) => UpdateStatusCount();
            dgv.RowsRemoved += (s, e) => UpdateStatusCount();

            // Cập nhật lần đầu
            UpdateStatusCount();

            // đảm bảo event SelectionChanged đã nối (nếu chưa)
            dgv.SelectionChanged += Dgv_SelectionChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private bool ValidateInputs()
        {
            bool ok = true;
            errorProvider.SetError(txtName, "");
            errorProvider.SetError(nudQty, "");


            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider.SetError(txtName, "Tên sản phẩm không được để trống.");
                ok = false;
            }
            if (nudQty.Value <= 0)
            {
                errorProvider.SetError(nudQty, "Số lượng phải lớn hơn 0.");
                ok = false;
            }
            return ok;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            var name = txtName.Text.Trim();
            var type = cbType.SelectedItem?.ToString() ?? "";
            var qty = (int)nudQty.Value;
            var status = rbCon.Checked ? "Còn" : "Hết";

            dgv.Rows.Add(name, type, qty, status);
            ClearInputs();
            UpdateStatusCount();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            cbType.SelectedIndex = -1;
            nudQty.Value = nudQty.Minimum;
            rbCon.Checked = false;
            rbHet.Checked = false;
            errorProvider.SetError(txtName, "");
            errorProvider.SetError(nudQty, "");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn 1 sản phẩm để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInputs()) return;

            var row = dgv.CurrentRow;
            // Giả định thứ tự cột: 0 = Name, 1 = Type, 2 = Quantity, 3 = Status
            // Nếu bạn có đặt Name cho cột, có thể dùng Cells["colName"] thay cho index.
            row.Cells[0].Value = txtName.Text.Trim();
            row.Cells[1].Value = cbType.SelectedItem?.ToString() ?? "";
            row.Cells[2].Value = (int)nudQty.Value;
            row.Cells[3].Value = rbCon.Checked ? "Còn" : "Hết";

            // Nếu muốn, bỏ chọn sau khi sửa:
            dgv.ClearSelection();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Vui lòng chọn 1 sản phẩm để xóa."); return; }
            var result = MessageBox.Show("Bạn có chắc muốn xóa dòng đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            dgv.Rows.RemoveAt(dgv.SelectedRows[0].Index);
            UpdateStatusCount();
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            var drv = dgv.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                txtName.Text = drv["Name"].ToString();
                var typeVal = drv["Type"].ToString();
                if (cbType.Items.Contains(typeVal)) cbType.SelectedItem = typeVal;
                else
                {
                    if (!string.IsNullOrEmpty(typeVal)) cbType.Items.Add(typeVal);
                    cbType.SelectedItem = typeVal;
                }
                nudQty.Value = Convert.ToInt32(drv["Quantity"]);
                if (drv["Status"].ToString() == "Còn") rbCon.Checked = true; else rbHet.Checked = true;
            }
        }

        private void UpdateStatusCount()
        {
            // đếm rows thực tế (loại trừ NewRow nếu AllowUserToAddRows = true)
            int count = dgv.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);
            tsslCount.Text = $"Tổng sản phẩm: {count}";
        }
    }
}
