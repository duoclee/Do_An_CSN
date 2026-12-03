using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmNhapSanPham : Form
    {
        SanPham sp = new SanPham();

        public frmNhapSanPham()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            DataTable dt = sp.getDSSanPham();
            gridView.DataSource = dt;

            string[,] hdr = {
                { "MaSP", "Mã SP" }, { "TenSP", "Tên sản phẩm" }, { "DonViTinh", "ĐVT" },
                { "SoLuongTon", "Tồn kho" }, { "HanSuDung", "Hạn dùng" }
            };
            foreach (DataGridViewColumn col in gridView.Columns)
                col.Visible = false;
            for (int i = 0; i < hdr.GetLength(0); i++)
            {
                gridView.Columns[hdr[i, 0]].Visible = true;
                gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
            }
            gridView.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";

            string chon = cb_SanPham.SelectedValue == null ? null : cb_SanPham.SelectedValue.ToString();
            cb_SanPham.DataSource = dt.Copy();
            cb_SanPham.ValueMember = "MaSP";
            cb_SanPham.DisplayMember = "TenSP";
            if (chon != null) cb_SanPham.SelectedValue = chon;
        }

        private void frmNhapSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                if (cb_SanPham.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!");
                    return;
                }
                if (!int.TryParse(txtSoLuongNhap.Text.Trim(), out int sl) || sl <= 0)
                {
                    MessageBox.Show("Số lượng nhập phải là số nguyên lớn hơn 0!");
                    return;
                }
                sp.nhapSoLuong(cb_SanPham.SelectedValue.ToString(), sl);
                LoadData();
                txtSoLuongNhap.Clear();
                MessageBox.Show("Đã nhập kho thành công!");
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
