using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmCayTrong : Form
    {
        CayTrong dal = new CayTrong();
        bool isAdding = false;

        public frmCayTrong()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSCayTrong(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaCT", "Mã CT" },
                { "TenCayTrong", "Tên cây trồng" },
                { "LoaiCayTrong", "Loại cây trồng" },
                { "MoTaCT", "Mô tả" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
        }

        private void frmCayTrong_Load(object sender, EventArgs e)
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
            txtMaCT.ReadOnly = true;
            txtMaCT.Text = dal.taoMaMoi();
            txtTenCayTrong.Clear();
            txtLoaiCayTrong.Clear();
            txtMoTaCT.Clear();
            gridView.ClearSelection();
            txtTenCayTrong.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maCT = txtMaCT.Text.Trim();
                string tenCayTrong = txtTenCayTrong.Text.Trim();
                string loaiCayTrong = txtLoaiCayTrong.Text.Trim();
                string moTaCT = txtMoTaCT.Text.Trim();
                if (maCT == "" || tenCayTrong == "" || loaiCayTrong == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }

                if (isAdding)
                    dal.addCayTrong(maCT, tenCayTrong, loaiCayTrong, moTaCT);
                else
                    dal.updateCayTrong(maCT, tenCayTrong, loaiCayTrong, moTaCT);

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
                string ma = txtMaCT.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteCayTrong(ma);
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
            txtMaCT.ReadOnly = true;
            txtMaCT.Text = Convert.ToString(r.Cells["MaCT"].Value);
            txtTenCayTrong.Text = Convert.ToString(r.Cells["TenCayTrong"].Value);
            txtLoaiCayTrong.Text = Convert.ToString(r.Cells["LoaiCayTrong"].Value);
            txtMoTaCT.Text = Convert.ToString(r.Cells["MoTaCT"].Value);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
