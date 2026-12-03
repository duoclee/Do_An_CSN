using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmDangNhap : Form
    {
        NhanVien nv = new NhanVien();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtTenDangNhap.Text.Trim();
                string pass = txtMatKhau.Text;
                if (user == "" || pass == "")
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                    return;
                }

                DataTable dt = nv.dangNhap(user, pass);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }

                UserSession.TenDangNhap = dt.Rows[0]["TenDangNhapNV"].ToString();
                UserSession.MaNV = dt.Rows[0]["MaNV"].ToString();
                UserSession.TenNV = dt.Rows[0]["HoTenNV"].ToString();
                UserSession.ChucVu = dt.Rows[0]["ChucVuNV"].ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đăng nhập: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
