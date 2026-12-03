namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Shown(object sender, EventArgs e)
        {
            if (!UserSession.DaDangNhap)
            {
                HienThiDangNhap();
            }
        }

        private void HienThiDangNhap()
        {
            using (frmDangNhap f = new frmDangNhap())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    PhanQuyenTheoChucVu();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void PhanQuyenTheoChucVu()
        {
            lblSubTitle.Text = string.Format(
                "Xin chào: {0} (Mã NV: {1}) - Chức vụ: {2}\r\nChọn chức năng trên thanh Menu để bắt đầu thao tác",
                UserSession.TenNV, UserSession.MaNV, UserSession.ChucVu);

            bool laQuanLy = UserSession.ChucVu.Contains("Quản lý");
            bool laBanHang = UserSession.ChucVu.Contains("bán hàng");
            bool laKho = UserSession.ChucVu.Contains("kho");

            // 1. Danh muc
            mnuDanhMuc.Enabled = laQuanLy || laBanHang || laKho;
            mnuSanPham.Enabled = laQuanLy || laBanHang || laKho;
            mnuNhomSanPham.Enabled = laQuanLy || laKho;
            mnuNhaSanXuat.Enabled = laQuanLy || laKho;
            mnuThanhPhan.Enabled = laQuanLy || laKho;
            mnuCayTrong.Enabled = laQuanLy || laKho;
            mnuNhapSanPham.Enabled = laQuanLy || laKho;

            // 2. Ban hang
            mnuBanHang.Enabled = laQuanLy || laBanHang;
            mnuKhachHang.Enabled = laQuanLy || laBanHang;
            mnuDatHang.Enabled = laQuanLy || laBanHang;
            mnuQuanLyDonHang.Enabled = laQuanLy || laBanHang;

            // 3. Nhan su
            mnuNhanSu.Enabled = laQuanLy;
            mnuNhanVien.Enabled = laQuanLy;

            // 4. Bao cao
            mnuBaoCao.Enabled = laQuanLy;
            mnuThongKe.Enabled = laQuanLy;

            // 5. He thong
            mnuDoiMatKhau.Enabled = true;
            mnuDangXuat.Enabled = true;
        }

        private void OpenChildForm(Form child)
        {
            child.StartPosition = FormStartPosition.CenterScreen;
            child.ShowDialog();
        }

        private void mnuSanPham_Click(object sender, EventArgs e) => OpenChildForm(new frmSanPham());
        private void mnuNhomSanPham_Click(object sender, EventArgs e) => OpenChildForm(new frmNhomSanPham());
        private void mnuNhaSanXuat_Click(object sender, EventArgs e) => OpenChildForm(new frmNhaSanXuat());
        private void mnuThanhPhan_Click(object sender, EventArgs e) => OpenChildForm(new frmThanhPhan());
        private void mnuCayTrong_Click(object sender, EventArgs e) => OpenChildForm(new frmCayTrong());
        private void mnuNhapSanPham_Click(object sender, EventArgs e) => OpenChildForm(new frmNhapSanPham());
        private void mnuKhachHang_Click(object sender, EventArgs e) => OpenChildForm(new frmKhachHang());
        private void mnuDatHang_Click(object sender, EventArgs e) => OpenChildForm(new frmDatHang());
        private void mnuQuanLyDonHang_Click(object sender, EventArgs e) => OpenChildForm(new frmQuanLyDonHang());
        private void mnuNhanVien_Click(object sender, EventArgs e) => OpenChildForm(new frmNhanVien());
        private void mnuThongKe_Click(object sender, EventArgs e) => OpenChildForm(new frmBaoCao());
        private void mnuDoiMatKhau_Click(object sender, EventArgs e) => OpenChildForm(new frmDoiMatKhau());

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            lblSubTitle.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            HienThiDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Application.Exit();
    }
}
