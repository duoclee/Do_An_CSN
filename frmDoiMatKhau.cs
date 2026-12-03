using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmDoiMatKhau : Form
    {
        NhanVien nv = new NhanVien();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Text = UserSession.TenDangNhap;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                string mkCu = txtMatKhauCu.Text;
                string mkMoi = txtMatKhauMoi.Text;
                string xacNhan = txtXacNhan.Text;

                if (mkCu == "" || mkMoi == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!");
                    return;
                }
                if (mkMoi.Length < 6)
                {
                    MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự!");
                    return;
                }
                if (mkMoi != xacNhan)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp!");
                    return;
                }

                DataTable dt = nv.dangNhap(UserSession.TenDangNhap, mkCu);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!");
                    return;
                }

                nv.doiMatKhau(UserSession.TenDangNhap, mkMoi);
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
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
