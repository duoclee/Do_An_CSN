using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmNhaSanXuat : Form
    {
        NhaSanXuat dal = new NhaSanXuat();
        bool isAdding = false;

        public frmNhaSanXuat()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSNhaSanXuat(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaNSX", "Mã NSX" },
                { "TenNSX", "Tên nhà sản xuất" },
                { "QuocGia", "Quốc gia" },
                { "DiaChiNSX", "Địa chỉ" },
                { "SoDienThoaiNSX", "Điện thoại" },
                { "EmailNSX", "Email" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
        }

        private void frmNhaSanXuat_Load(object sender, EventArgs e)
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
            txtMaNSX.ReadOnly = true;
            txtMaNSX.Text = dal.taoMaMoi();
            txtTenNSX.Clear();
            txtQuocGia.Clear();
            txtDiaChiNSX.Clear();
            txtSoDienThoaiNSX.Clear();
            txtEmailNSX.Clear();
            gridView.ClearSelection();
            txtTenNSX.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maNSX = txtMaNSX.Text.Trim();
                string tenNSX = txtTenNSX.Text.Trim();
                string quocGia = txtQuocGia.Text.Trim();
                string diaChiNSX = txtDiaChiNSX.Text.Trim();
                string soDienThoaiNSX = txtSoDienThoaiNSX.Text.Trim();
                string emailNSX = txtEmailNSX.Text.Trim();
                if (maNSX == "" || tenNSX == "" || quocGia == "" || diaChiNSX == "" || soDienThoaiNSX == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }

                if (isAdding)
                    dal.addNhaSanXuat(maNSX, tenNSX, quocGia, diaChiNSX, soDienThoaiNSX, emailNSX);
                else
                    dal.updateNhaSanXuat(maNSX, tenNSX, quocGia, diaChiNSX, soDienThoaiNSX, emailNSX);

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
                string ma = txtMaNSX.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteNhaSanXuat(ma);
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
            txtMaNSX.ReadOnly = true;
            txtMaNSX.Text = Convert.ToString(r.Cells["MaNSX"].Value);
            txtTenNSX.Text = Convert.ToString(r.Cells["TenNSX"].Value);
            txtQuocGia.Text = Convert.ToString(r.Cells["QuocGia"].Value);
            txtDiaChiNSX.Text = Convert.ToString(r.Cells["DiaChiNSX"].Value);
            txtSoDienThoaiNSX.Text = Convert.ToString(r.Cells["SoDienThoaiNSX"].Value);
            txtEmailNSX.Text = Convert.ToString(r.Cells["EmailNSX"].Value);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
