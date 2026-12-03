using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmKhachHang : Form
    {
        KhachHang dal = new KhachHang();
        bool isAdding = false;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSKhachHang(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaKH", "Mã KH" },
                { "TenKH", "Tên khách hàng" },
                { "SoDienThoaiKH", "Điện thoại" },
                { "EmailKH", "Email" },
                { "DiaChiKH", "Địa chỉ" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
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
            txtMaKH.ReadOnly = true;
            txtMaKH.Text = dal.taoMaMoi();
            txtTenKH.Clear();
            txtSoDienThoaiKH.Clear();
            txtEmailKH.Clear();
            txtDiaChiKH.Clear();
            gridView.ClearSelection();
            txtTenKH.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maKH = txtMaKH.Text.Trim();
                string tenKH = txtTenKH.Text.Trim();
                string soDienThoaiKH = txtSoDienThoaiKH.Text.Trim();
                string emailKH = txtEmailKH.Text.Trim();
                string diaChiKH = txtDiaChiKH.Text.Trim();
                if (maKH == "" || tenKH == "" || soDienThoaiKH == "" || diaChiKH == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }

                if (isAdding)
                    dal.addKhachHang(maKH, tenKH, soDienThoaiKH, emailKH, diaChiKH);
                else
                    dal.updateKhachHang(maKH, tenKH, soDienThoaiKH, emailKH, diaChiKH);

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
                string ma = txtMaKH.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteKhachHang(ma);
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
            txtMaKH.ReadOnly = true;
            txtMaKH.Text = Convert.ToString(r.Cells["MaKH"].Value);
            txtTenKH.Text = Convert.ToString(r.Cells["TenKH"].Value);
            txtSoDienThoaiKH.Text = Convert.ToString(r.Cells["SoDienThoaiKH"].Value);
            txtEmailKH.Text = Convert.ToString(r.Cells["EmailKH"].Value);
            txtDiaChiKH.Text = Convert.ToString(r.Cells["DiaChiKH"].Value);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
