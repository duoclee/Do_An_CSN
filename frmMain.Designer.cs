namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubTitle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripMenuItem mnuNhomSanPham;
        private ToolStripMenuItem mnuNhaSanXuat;
        private ToolStripMenuItem mnuThanhPhan;
        private ToolStripMenuItem mnuCayTrong;
        private ToolStripMenuItem mnuNhapSanPham;
        private ToolStripMenuItem mnuBanHang;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuDatHang;
        private ToolStripMenuItem mnuQuanLyDonHang;
        private ToolStripMenuItem mnuNhanSu;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubTitle = new Label();
            menuStrip1 = new MenuStrip();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            mnuNhomSanPham = new ToolStripMenuItem();
            mnuNhaSanXuat = new ToolStripMenuItem();
            mnuThanhPhan = new ToolStripMenuItem();
            mnuCayTrong = new ToolStripMenuItem();
            mnuNhapSanPham = new ToolStripMenuItem();
            mnuBanHang = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuDatHang = new ToolStripMenuItem();
            mnuQuanLyDonHang = new ToolStripMenuItem();
            mnuNhanSu = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuHeThong = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            SuspendLayout();
            menuStrip1.SuspendLayout();
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDanhMuc, mnuBanHang, mnuNhanSu, mnuBaoCao, mnuHeThong });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuSanPham, mnuNhomSanPham, mnuNhaSanXuat, mnuThanhPhan, mnuCayTrong, mnuNhapSanPham });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Text = "Danh mục";
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.Text = "Sản phẩm";
            mnuSanPham.Click += mnuSanPham_Click;
            mnuNhomSanPham.Name = "mnuNhomSanPham";
            mnuNhomSanPham.Text = "Nhóm sản phẩm";
            mnuNhomSanPham.Click += mnuNhomSanPham_Click;
            mnuNhaSanXuat.Name = "mnuNhaSanXuat";
            mnuNhaSanXuat.Text = "Nhà sản xuất";
            mnuNhaSanXuat.Click += mnuNhaSanXuat_Click;
            mnuThanhPhan.Name = "mnuThanhPhan";
            mnuThanhPhan.Text = "Thành phần";
            mnuThanhPhan.Click += mnuThanhPhan_Click;
            mnuCayTrong.Name = "mnuCayTrong";
            mnuCayTrong.Text = "Cây trồng";
            mnuCayTrong.Click += mnuCayTrong_Click;
            mnuNhapSanPham.Name = "mnuNhapSanPham";
            mnuNhapSanPham.Text = "Nhập kho sản phẩm";
            mnuNhapSanPham.Click += mnuNhapSanPham_Click;
            mnuBanHang.DropDownItems.AddRange(new ToolStripItem[] { mnuKhachHang, mnuDatHang, mnuQuanLyDonHang });
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.Text = "Bán hàng";
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            mnuDatHang.Name = "mnuDatHang";
            mnuDatHang.Text = "Lập đơn hàng";
            mnuDatHang.Click += mnuDatHang_Click;
            mnuQuanLyDonHang.Name = "mnuQuanLyDonHang";
            mnuQuanLyDonHang.Text = "Quản lý đơn hàng";
            mnuQuanLyDonHang.Click += mnuQuanLyDonHang_Click;
            mnuNhanSu.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien });
            mnuNhanSu.Name = "mnuNhanSu";
            mnuNhanSu.Text = "Nhân sự";
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Text = "Báo cáo";
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê doanh thu";
            mnuThongKe.Click += mnuThongKe_Click;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(1000, 60);
            lblTitle.Location = new Point(0, 150);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ CỬA HÀNG VẬT TƯ NÔNG NGHIỆP";
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = false;
            lblSubTitle.Size = new Size(1000, 80);
            lblSubTitle.Location = new Point(0, 230);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            lblSubTitle.Font = new Font("Segoe UI", 12F);
            lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubTitle.TabIndex = 1;
            // 
            // frmMain
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1000, 560);
            Controls.Add(lblTitle);
            Controls.Add(lblSubTitle);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng vật tư nông nghiệp";
            FormBorderStyle = FormBorderStyle.Sizable;
            Shown += frmMain_Shown;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
