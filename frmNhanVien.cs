using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmNhanVien : Form
    {
        NhanVien dal = new NhanVien();
        bool isAdding = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSNhanVien(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaNV", "Mã NV" },
                { "HoTenNV", "Họ tên" },
                { "GioiTinhNV", "Giới tính" },
                { "NgaySinhNV", "Ngày sinh" },
                { "SoDienThoaiNV", "Điện thoại" },
                { "ChucVuNV", "Chức vụ" },
                { "TenDangNhapNV", "Tên đăng nhập" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
            if (gridView.Columns.Contains("NgaySinhNV")) gridView.Columns["NgaySinhNV"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadGrid();
            btnThem_Click(sender, e);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnLoadGrid_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadCombos();
            LoadGrid();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txtMaNV.ReadOnly = true;
            txtMaNV.Text = dal.taoMaMoi();
            txtHoTenNV.Clear();
            if (cbGioiTinhNV.Items.Count > 0) cbGioiTinhNV.SelectedIndex = 0;
            dtpNgaySinhNV.Value = DateTime.Today;
            txtSoDienThoaiNV.Clear();
            if (cbChucVuNV.Items.Count > 0) cbChucVuNV.SelectedIndex = 0;
            txtTenDangNhapNV.Clear();
            txtMatKhauNV.Clear();
            gridView.ClearSelection();
            txtHoTenNV.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maNV = txtMaNV.Text.Trim();
                string hoTenNV = txtHoTenNV.Text.Trim();
                string gioiTinhNV = cbGioiTinhNV.Text;
                DateTime ngaySinhNV = dtpNgaySinhNV.Value.Date;
                string soDienThoaiNV = txtSoDienThoaiNV.Text.Trim();
                string chucVuNV = cbChucVuNV.Text;
                string tenDangNhapNV = txtTenDangNhapNV.Text.Trim();
                string matKhauNV = txtMatKhauNV.Text;
                if (maNV == "" || hoTenNV == "" || gioiTinhNV == "" || soDienThoaiNV == "" || chucVuNV == "" || tenDangNhapNV == "" || (isAdding && matKhauNV == ""))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }
                if (matKhauNV != "" && matKhauNV.Length < 6)
                {
                    MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!");
                    return;
                }

                if (isAdding)
                    dal.addNhanVien(maNV, hoTenNV, gioiTinhNV, ngaySinhNV, soDienThoaiNV, chucVuNV, tenDangNhapNV, matKhauNV);
                else
                    dal.updateNhanVien(maNV, hoTenNV, gioiTinhNV, ngaySinhNV, soDienThoaiNV, chucVuNV, tenDangNhapNV, matKhauNV);

                LoadGrid();
                MessageBox.Show("Đã lưu dữ liệu thành công!");
                btnThem_Click(sender, e);
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaNV.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteNhanVien(ma);
                    LoadGrid();
                    btnThem_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void gridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            isAdding = false;
            DataGridViewRow r = gridView.Rows[e.RowIndex];
            txtMaNV.ReadOnly = true;
            txtMaNV.Text = Convert.ToString(r.Cells["MaNV"].Value);
            txtHoTenNV.Text = Convert.ToString(r.Cells["HoTenNV"].Value);
            cbGioiTinhNV.SelectedItem = Convert.ToString(r.Cells["GioiTinhNV"].Value);
            if (r.Cells["NgaySinhNV"].Value is DateTime dNgaySinhNV) dtpNgaySinhNV.Value = dNgaySinhNV;
            txtSoDienThoaiNV.Text = Convert.ToString(r.Cells["SoDienThoaiNV"].Value);
            cbChucVuNV.SelectedItem = Convert.ToString(r.Cells["ChucVuNV"].Value);
            txtTenDangNhapNV.Text = Convert.ToString(r.Cells["TenDangNhapNV"].Value);
            txtMatKhauNV.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
