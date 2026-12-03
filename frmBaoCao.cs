using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmBaoCao : Form
    {
        BaoCao bc = new BaoCao();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            txtNam.Text = DateTime.Now.Year.ToString();
            btnBaoCaoQuy_Click(sender, e);
        }

        private void chkTatCaNam_CheckedChanged(object sender, EventArgs e)
        {
            txtNam.Enabled = !chkTatCaNam.Checked;
        }

        private void HienThi(DataTable dt)
        {
            gridView.DataSource = dt;
            string[,] hdr = {
                { "Nam", "Năm" }, { "Quy", "Quý" }, { "SoDonHang", "Số đơn hàng" },
                { "TongSoLuongBan", "Tổng SL bán" }, { "TongDoanhThu", "Tổng doanh thu" }
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
            gridView.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";

            decimal tong = 0;
            foreach (DataRow row in dt.Rows)
                tong += Convert.ToDecimal(row["TongDoanhThu"]);
            lblTong.Text = "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
        }

        private void btnBaoCaoQuy_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = null;
                if (!chkTatCaNam.Checked)
                {
                    if (!int.TryParse(txtNam.Text.Trim(), out int n))
                    {
                        MessageBox.Show("Năm không hợp lệ!");
                        return;
                    }
                    nam = n;
                }
                HienThi(bc.getBaoCaoTheoQuy(nam));
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnBaoCaoNam_Click(object sender, EventArgs e)
        {
            try
            {
                HienThi(bc.getBaoCaoTheoNam());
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
