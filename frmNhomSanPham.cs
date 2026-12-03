using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmNhomSanPham : Form
    {
        NhomSanPham dal = new NhomSanPham();
        bool isAdding = false;

        public frmNhomSanPham()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSNhomSanPham(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaNhom", "Mã nhóm" },
                { "TenNhom", "Tên nhóm" },
                { "MoTa", "Mô tả" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
        }

        private void frmNhomSanPham_Load(object sender, EventArgs e)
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
            txtMaNhom.ReadOnly = true;
            txtMaNhom.Text = dal.taoMaMoi();
            txtTenNhom.Clear();
            txtMoTa.Clear();
            gridView.ClearSelection();
            txtTenNhom.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maNhom = txtMaNhom.Text.Trim();
                string tenNhom = txtTenNhom.Text.Trim();
                string moTa = txtMoTa.Text.Trim();
                if (maNhom == "" || tenNhom == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }

                if (isAdding)
                    dal.addNhomSanPham(maNhom, tenNhom, moTa);
                else
                    dal.updateNhomSanPham(maNhom, tenNhom, moTa);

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
                string ma = txtMaNhom.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteNhomSanPham(ma);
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
            txtMaNhom.ReadOnly = true;
            txtMaNhom.Text = Convert.ToString(r.Cells["MaNhom"].Value);
            txtTenNhom.Text = Convert.ToString(r.Cells["TenNhom"].Value);
            txtMoTa.Text = Convert.ToString(r.Cells["MoTa"].Value);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
