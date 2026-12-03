using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmThanhPhan : Form
    {
        ThanhPhan dal = new ThanhPhan();
        bool isAdding = false;

        public frmThanhPhan()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSThanhPhan(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaTP", "Mã TP" },
                { "TenThanhPhan", "Tên thành phần" },
                { "MoTaTP", "Mô tả" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
        }

        private void frmThanhPhan_Load(object sender, EventArgs e)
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
            txtMaTP.ReadOnly = true;
            txtMaTP.Text = dal.taoMaMoi();
            txtTenThanhPhan.Clear();
            txtMoTaTP.Clear();
            gridView.ClearSelection();
            txtTenThanhPhan.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maTP = txtMaTP.Text.Trim();
                string tenThanhPhan = txtTenThanhPhan.Text.Trim();
                string moTaTP = txtMoTaTP.Text.Trim();
                if (maTP == "" || tenThanhPhan == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }

                if (isAdding)
                    dal.addThanhPhan(maTP, tenThanhPhan, moTaTP);
                else
                    dal.updateThanhPhan(maTP, tenThanhPhan, moTaTP);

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
                string ma = txtMaTP.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteThanhPhan(ma);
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
            txtMaTP.ReadOnly = true;
            txtMaTP.Text = Convert.ToString(r.Cells["MaTP"].Value);
            txtTenThanhPhan.Text = Convert.ToString(r.Cells["TenThanhPhan"].Value);
            txtMoTaTP.Text = Convert.ToString(r.Cells["MoTaTP"].Value);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
