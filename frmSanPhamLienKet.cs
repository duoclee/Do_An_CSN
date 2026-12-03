using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmSanPhamLienKet : Form
    {
        SanPham sp = new SanPham();
        ThanhPhan tp = new ThanhPhan();
        CayTrong ct = new CayTrong();
        string maSP;

        public frmSanPhamLienKet(string maSP, string tenSP)
        {
            InitializeComponent();
            this.maSP = maSP;
            lblTitle.Text = "THÀNH PHẦN VÀ CÂY TRỒNG - " + maSP + " - " + tenSP;
        }

        private void LoadGrids()
        {
            gridThanhPhan.DataSource = sp.getThanhPhanCuaSP(maSP);
            gridThanhPhan.Columns["MaTP"].HeaderText = "Mã TP";
            gridThanhPhan.Columns["TenThanhPhan"].HeaderText = "Tên thành phần";
            gridThanhPhan.Columns["TLTP"].HeaderText = "Tỷ lệ (%)";

            gridCayTrong.DataSource = sp.getCayTrongCuaSP(maSP);
            gridCayTrong.Columns["MaCT"].HeaderText = "Mã CT";
            gridCayTrong.Columns["TenCayTrong"].HeaderText = "Tên cây trồng";
            gridCayTrong.Columns["LoaiCayTrong"].HeaderText = "Loại cây trồng";
            gridCayTrong.Columns["SLCT"].HeaderText = "Lượng dùng / ha (SLCT)";
        }

        private void frmSanPhamLienKet_Load(object sender, EventArgs e)
        {
            cbThanhPhan.DataSource = tp.getDSThanhPhan();
            cbThanhPhan.ValueMember = "MaTP";
            cbThanhPhan.DisplayMember = "TenThanhPhan";

            cbCayTrong.DataSource = ct.getDSCayTrong();
            cbCayTrong.ValueMember = "MaCT";
            cbCayTrong.DisplayMember = "TenCayTrong";

            LoadGrids();
        }

        private void gridThanhPhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = gridThanhPhan.Rows[e.RowIndex];
            cbThanhPhan.SelectedValue = r.Cells["MaTP"].Value;
            txtTLTP.Text = Convert.ToString(r.Cells["TLTP"].Value);
        }

        private void gridCayTrong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = gridCayTrong.Rows[e.RowIndex];
            cbCayTrong.SelectedValue = r.Cells["MaCT"].Value;
            txtSLCT.Text = Convert.ToString(r.Cells["SLCT"].Value);
        }

        private void btnLuuTP_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbThanhPhan.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn thành phần!");
                    return;
                }
                if (!decimal.TryParse(txtTLTP.Text.Trim(), out decimal tl) || tl <= 0 || tl > 100)
                {
                    MessageBox.Show("Tỷ lệ thành phần phải là số trong khoảng (0 - 100]!");
                    return;
                }
                sp.luuThanhPhanSP(maSP, cbThanhPhan.SelectedValue.ToString(), tl);
                LoadGrids();
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnXoaTP_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridThanhPhan.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                    return;
                }
                string maTP = gridThanhPhan.CurrentRow.Cells["MaTP"].Value.ToString();
                if (MessageBox.Show("Xóa thành phần " + maTP + " khỏi sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    sp.xoaThanhPhanSP(maSP, maTP);
                    LoadGrids();
                }
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnLuuCT_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbCayTrong.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn cây trồng!");
                    return;
                }
                if (!int.TryParse(txtSLCT.Text.Trim(), out int sl) || sl <= 0)
                {
                    MessageBox.Show("Lượng dùng / ha (SLCT) phải là số nguyên dương!");
                    return;
                }
                sp.luuCayTrongSP(maSP, cbCayTrong.SelectedValue.ToString(), sl);
                LoadGrids();
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridCayTrong.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                    return;
                }
                string maCT = gridCayTrong.CurrentRow.Cells["MaCT"].Value.ToString();
                if (MessageBox.Show("Xóa cây trồng " + maCT + " khỏi sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    sp.xoaCayTrongSP(maSP, maCT);
                    LoadGrids();
                }
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
