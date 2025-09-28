using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace BT_QuanLyThongTinSinhVien
{
    public partial class FrmQuanLyThongTinSinhVien : Form
    {
        private DataTable dtSinhVien = new DataTable();

        public FrmQuanLyThongTinSinhVien()
        {
            InitializeComponent();
            this.Load += FrmQuanLyThongTinSinhVien_Load;
        }

        private void FrmQuanLyThongTinSinhVien_Load(object sender, EventArgs e)
        {
            // Khởi tạo DataTable
            dtSinhVien = new DataTable();
            dtSinhVien.Columns.Add("MSSV", typeof(string));
            dtSinhVien.Columns.Add("HoTen", typeof(string));
            dtSinhVien.Columns.Add("GioiTinh", typeof(string));
            dtSinhVien.Columns.Add("DiemTB", typeof(double));
            dtSinhVien.Columns.Add("ChuyenNganh", typeof(string));

            // Gán cho DataGridView
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.DataSource = dtSinhVien;

            // Thêm chuyên ngành vào combobox
            cboChuyenNghanh.Items.Clear();
            cboChuyenNghanh.Items.AddRange(new string[] { "QTKD", "CNTT", "NNA" });
            cboChuyenNghanh.SelectedIndex = -1;

            // Bắt sự kiện thay đổi chọn dòng để load dữ liệu
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
        }

        // Nút Thêm/Sửa
        private void btnSave_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            string hoten = txtHoTen.Text.Trim();
            string gioitinh = rdoNam.Checked ? "Nam" : "Nữ";
            string chuyennganh = cboChuyenNghanh.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(hoten) || string.IsNullOrEmpty(chuyennganh))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm TB phải là số từ 0 đến 10!");
                return;
            }

            // Kiểm tra tồn tại MSSV
            var row = dtSinhVien.AsEnumerable().FirstOrDefault(r => r["MSSV"].ToString() == mssv);

            if (row != null)
            {
                // Sửa
                row["HoTen"] = hoten;
                row["GioiTinh"] = gioitinh;
                row["DiemTB"] = diem;
                row["ChuyenNganh"] = chuyennganh;
                MessageBox.Show("Cập nhật sinh viên thành công!");
            }
            else
            {
                // Thêm
                DataRow newRow = dtSinhVien.NewRow();
                newRow["MSSV"] = mssv;
                newRow["HoTen"] = hoten;
                newRow["GioiTinh"] = gioitinh;
                newRow["DiemTB"] = diem;
                newRow["ChuyenNganh"] = chuyennganh;
                dtSinhVien.Rows.Add(newRow);
                MessageBox.Show("Thêm sinh viên thành công!");
            }

            UpdateCounts();
            ClearInputs();
        }

        // Nút Xóa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa!");
                return;
            }

            string mssv = dgvSinhVien.SelectedRows[0].Cells["MSSV"].Value.ToString();
            var row = dtSinhVien.AsEnumerable().FirstOrDefault(r => r["MSSV"].ToString() == mssv);

            if (row != null)
            {
                dtSinhVien.Rows.Remove(row);
                MessageBox.Show("Xóa sinh viên thành công!");
            }

            UpdateCounts();
            ClearInputs();
        }

        // Khi chọn dòng → load dữ liệu vào form (không dùng CellClick, dùng SelectionChanged)
        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count > 0)
            {
                var selectedRow = dgvSinhVien.SelectedRows[0];

                txtMSSV.Text = selectedRow.Cells["MSSV"].Value?.ToString();
                txtHoTen.Text = selectedRow.Cells["HoTen"].Value?.ToString();
                txtDiemTB.Text = selectedRow.Cells["DiemTB"].Value?.ToString();
                cboChuyenNghanh.SelectedItem = selectedRow.Cells["ChuyenNganh"].Value?.ToString();

                string gioitinh = selectedRow.Cells["GioiTinh"].Value?.ToString();
                if (gioitinh == "Nam") rdoNam.Checked = true;
                else rdoNu.Checked = true;
            }
        }

        // Cập nhật tổng số SV Nam/Nữ
        private void UpdateCounts()
        {
            int nam = dtSinhVien.AsEnumerable().Count(r => r["GioiTinh"].ToString() == "Nam");
            int nu = dtSinhVien.Rows.Count - nam;

            txtTongNam.Text = nam.ToString();
            txtTongNu.Text = nu.ToString();
        }

        // Xóa form nhập
        private void ClearInputs()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cboChuyenNghanh.SelectedIndex = -1;
            rdoNam.Checked = true;
            dgvSinhVien.ClearSelection();
        }
    }
}