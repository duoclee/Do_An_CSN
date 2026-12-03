namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmDatHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaDH;
        private TextBox txtMaDH;
        private Label lblNgayLap;
        private DateTimePicker dtpNgayLap;
        private Label lblKhachHang;
        private ComboBox cb_KhachHang;
        private Button btnCapNhatKH;
        private Label lblNhanVien;
        private ComboBox cb_NhanVien;
        private Label lblHinhThuc;
        private ComboBox cb_HinhThuc;
        private Label lblTTThanhToan;
        private ComboBox cb_TTThanhToan;
        private Label lblTTGiaoHang;
        private ComboBox cb_TTGiaoHang;
        private Label lblDiaChiGiao;
        private TextBox txtDiaChiGiao;
        private CheckBox chkNgayGiao;
        private DateTimePicker dtpNgayGiao;
        private Label lblGiamGia;
        private TextBox txtGiamGia;
        private Label lblPhanTram;
        private Label lblSec;
        private Label lblSanPham;
        private ComboBox cb_SanPham;
        private Label lblSL;
        private TextBox txtSoLuong;
        private Button btnThemSP;
        private Button btnXoaSP;
        private DataGridView gridView;
        private Label lblTongTien;
        private Button btnTaoDon;
        private Button btnLamMoi;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaDH = new Label();
            txtMaDH = new TextBox();
            lblNgayLap = new Label();
            dtpNgayLap = new DateTimePicker();
            lblKhachHang = new Label();
            cb_KhachHang = new ComboBox();
            btnCapNhatKH = new Button();
            lblNhanVien = new Label();
            cb_NhanVien = new ComboBox();
            lblHinhThuc = new Label();
            cb_HinhThuc = new ComboBox();
            lblTTThanhToan = new Label();
            cb_TTThanhToan = new ComboBox();
            lblTTGiaoHang = new Label();
            cb_TTGiaoHang = new ComboBox();
            lblDiaChiGiao = new Label();
            txtDiaChiGiao = new TextBox();
            chkNgayGiao = new CheckBox();
            dtpNgayGiao = new DateTimePicker();
            lblGiamGia = new Label();
            txtGiamGia = new TextBox();
            lblPhanTram = new Label();
            lblSec = new Label();
            lblSanPham = new Label();
            cb_SanPham = new ComboBox();
            lblSL = new Label();
            txtSoLuong = new TextBox();
            btnThemSP = new Button();
            btnXoaSP = new Button();
            gridView = new DataGridView();
            lblTongTien = new Label();
            btnTaoDon = new Button();
            btnLamMoi = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(1000, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "LẬP ĐƠN HÀNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaDH
            // 
            lblMaDH.AutoSize = true;
            lblMaDH.Location = new Point(30, 68);
            lblMaDH.Name = "lblMaDH";
            lblMaDH.Text = "Mã đơn hàng";
            lblMaDH.TabIndex = 1;
            // 
            // txtMaDH
            // 
            txtMaDH.Size = new Size(160, 25);
            txtMaDH.Location = new Point(150, 65);
            txtMaDH.Name = "txtMaDH";
            txtMaDH.ReadOnly = true;
            txtMaDH.TabIndex = 2;
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Location = new Point(340, 68);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Text = "Ngày lập";
            lblNgayLap.TabIndex = 3;
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Size = new Size(160, 25);
            dtpNgayLap.Location = new Point(440, 65);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            dtpNgayLap.TabIndex = 4;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(30, 108);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Text = "Khách hàng *";
            lblKhachHang.TabIndex = 5;
            // 
            // cb_KhachHang
            // 
            cb_KhachHang.Size = new Size(250, 25);
            cb_KhachHang.Location = new Point(150, 105);
            cb_KhachHang.Name = "cb_KhachHang";
            cb_KhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_KhachHang.FormattingEnabled = true;
            cb_KhachHang.TabIndex = 6;
            cb_KhachHang.SelectedIndexChanged += cb_KhachHang_SelectedIndexChanged;
            // 
            // btnCapNhatKH
            // 
            btnCapNhatKH.Size = new Size(90, 30);
            btnCapNhatKH.Location = new Point(410, 103);
            btnCapNhatKH.Name = "btnCapNhatKH";
            btnCapNhatKH.Text = "Thêm KH";
            btnCapNhatKH.UseVisualStyleBackColor = true;
            btnCapNhatKH.TabIndex = 7;
            btnCapNhatKH.Click += btnCapNhatKH_Click;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(520, 108);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Text = "Nhân viên lập";
            lblNhanVien.TabIndex = 8;
            // 
            // cb_NhanVien
            // 
            cb_NhanVien.Size = new Size(230, 25);
            cb_NhanVien.Location = new Point(630, 105);
            cb_NhanVien.Name = "cb_NhanVien";
            cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_NhanVien.FormattingEnabled = true;
            cb_NhanVien.TabIndex = 9;
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.Location = new Point(30, 148);
            lblHinhThuc.Name = "lblHinhThuc";
            lblHinhThuc.Text = "Hình thức TT";
            lblHinhThuc.TabIndex = 10;
            // 
            // cb_HinhThuc
            // 
            cb_HinhThuc.Size = new Size(160, 25);
            cb_HinhThuc.Location = new Point(150, 145);
            cb_HinhThuc.Name = "cb_HinhThuc";
            cb_HinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_HinhThuc.FormattingEnabled = true;
            cb_HinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ", "COD" });
            cb_HinhThuc.TabIndex = 11;
            // 
            // lblTTThanhToan
            // 
            lblTTThanhToan.AutoSize = true;
            lblTTThanhToan.Location = new Point(340, 148);
            lblTTThanhToan.Name = "lblTTThanhToan";
            lblTTThanhToan.Text = "TT thanh toán";
            lblTTThanhToan.TabIndex = 12;
            // 
            // cb_TTThanhToan
            // 
            cb_TTThanhToan.Size = new Size(160, 25);
            cb_TTThanhToan.Location = new Point(460, 145);
            cb_TTThanhToan.Name = "cb_TTThanhToan";
            cb_TTThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTThanhToan.FormattingEnabled = true;
            cb_TTThanhToan.Items.AddRange(new object[] { "Chưa thanh toán", "Đã thanh toán" });
            cb_TTThanhToan.TabIndex = 13;
            // 
            // lblTTGiaoHang
            // 
            lblTTGiaoHang.AutoSize = true;
            lblTTGiaoHang.Location = new Point(660, 148);
            lblTTGiaoHang.Name = "lblTTGiaoHang";
            lblTTGiaoHang.Text = "TT giao hàng";
            lblTTGiaoHang.TabIndex = 14;
            // 
            // cb_TTGiaoHang
            // 
            cb_TTGiaoHang.Size = new Size(160, 25);
            cb_TTGiaoHang.Location = new Point(770, 145);
            cb_TTGiaoHang.Name = "cb_TTGiaoHang";
            cb_TTGiaoHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTGiaoHang.FormattingEnabled = true;
            cb_TTGiaoHang.Items.AddRange(new object[] { "Chờ xử lý", "Đang giao", "Đã giao" });
            cb_TTGiaoHang.TabIndex = 15;
            // 
            // lblDiaChiGiao
            // 
            lblDiaChiGiao.AutoSize = true;
            lblDiaChiGiao.Location = new Point(30, 188);
            lblDiaChiGiao.Name = "lblDiaChiGiao";
            lblDiaChiGiao.Text = "Địa chỉ giao *";
            lblDiaChiGiao.TabIndex = 16;
            // 
            // txtDiaChiGiao
            // 
            txtDiaChiGiao.Size = new Size(450, 25);
            txtDiaChiGiao.Location = new Point(150, 185);
            txtDiaChiGiao.Name = "txtDiaChiGiao";
            txtDiaChiGiao.TabIndex = 17;
            // 
            // chkNgayGiao
            // 
            chkNgayGiao.Location = new Point(630, 187);
            chkNgayGiao.Name = "chkNgayGiao";
            chkNgayGiao.Text = "Ngày giao";
            chkNgayGiao.AutoSize = true;
            chkNgayGiao.UseVisualStyleBackColor = true;
            chkNgayGiao.TabIndex = 18;
            chkNgayGiao.CheckedChanged += chkNgayGiao_CheckedChanged;
            // 
            // dtpNgayGiao
            // 
            dtpNgayGiao.Size = new Size(160, 25);
            dtpNgayGiao.Location = new Point(740, 185);
            dtpNgayGiao.Name = "dtpNgayGiao";
            dtpNgayGiao.Format = DateTimePickerFormat.Custom;
            dtpNgayGiao.CustomFormat = "dd/MM/yyyy";
            dtpNgayGiao.Enabled = false;
            dtpNgayGiao.TabIndex = 19;
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(30, 228);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Text = "Giảm giá";
            lblGiamGia.TabIndex = 20;
            // 
            // txtGiamGia
            // 
            txtGiamGia.Size = new Size(80, 25);
            txtGiamGia.Location = new Point(150, 225);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.TabIndex = 21;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            // 
            // lblPhanTram
            // 
            lblPhanTram.AutoSize = true;
            lblPhanTram.Location = new Point(235, 228);
            lblPhanTram.Name = "lblPhanTram";
            lblPhanTram.Text = "%";
            lblPhanTram.TabIndex = 22;
            // 
            // lblSec
            // 
            lblSec.AutoSize = true;
            lblSec.Location = new Point(30, 270);
            lblSec.Name = "lblSec";
            lblSec.Text = "CHỌN SẢN PHẨM";
            lblSec.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec.TabIndex = 23;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(30, 308);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Text = "Sản phẩm";
            lblSanPham.TabIndex = 24;
            // 
            // cb_SanPham
            // 
            cb_SanPham.Size = new Size(340, 25);
            cb_SanPham.Location = new Point(110, 305);
            cb_SanPham.Name = "cb_SanPham";
            cb_SanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_SanPham.FormattingEnabled = true;
            cb_SanPham.TabIndex = 25;
            // 
            // lblSL
            // 
            lblSL.AutoSize = true;
            lblSL.Location = new Point(470, 308);
            lblSL.Name = "lblSL";
            lblSL.Text = "Số lượng";
            lblSL.TabIndex = 26;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Size = new Size(70, 25);
            txtSoLuong.Location = new Point(545, 305);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.TabIndex = 27;
            // 
            // btnThemSP
            // 
            btnThemSP.Size = new Size(130, 32);
            btnThemSP.Location = new Point(635, 302);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Text = "Thêm vào đơn";
            btnThemSP.UseVisualStyleBackColor = true;
            btnThemSP.TabIndex = 28;
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Size = new Size(110, 32);
            btnXoaSP.Location = new Point(775, 302);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Text = "Xóa dòng";
            btnXoaSP.UseVisualStyleBackColor = true;
            btnXoaSP.TabIndex = 29;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(940, 210);
            gridView.Location = new Point(30, 345);
            gridView.Name = "gridView";
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.ReadOnly = true;
            gridView.MultiSelect = false;
            gridView.RowHeadersVisible = false;
            gridView.BackgroundColor = Color.White;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.TabIndex = 30;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(30, 570);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Firebrick;
            lblTongTien.TabIndex = 31;
            // 
            // btnTaoDon
            // 
            btnTaoDon.Size = new Size(150, 38);
            btnTaoDon.Location = new Point(30, 615);
            btnTaoDon.Name = "btnTaoDon";
            btnTaoDon.Text = "Tạo đơn hàng";
            btnTaoDon.UseVisualStyleBackColor = true;
            btnTaoDon.TabIndex = 32;
            btnTaoDon.Click += btnTaoDon_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Size = new Size(120, 38);
            btnLamMoi.Location = new Point(190, 615);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.TabIndex = 33;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 38);
            btnThoat.Location = new Point(320, 615);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 34;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDatHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1000, 675);
            Controls.Add(lblTitle);
            Controls.Add(lblMaDH);
            Controls.Add(txtMaDH);
            Controls.Add(lblNgayLap);
            Controls.Add(dtpNgayLap);
            Controls.Add(lblKhachHang);
            Controls.Add(cb_KhachHang);
            Controls.Add(btnCapNhatKH);
            Controls.Add(lblNhanVien);
            Controls.Add(cb_NhanVien);
            Controls.Add(lblHinhThuc);
            Controls.Add(cb_HinhThuc);
            Controls.Add(lblTTThanhToan);
            Controls.Add(cb_TTThanhToan);
            Controls.Add(lblTTGiaoHang);
            Controls.Add(cb_TTGiaoHang);
            Controls.Add(lblDiaChiGiao);
            Controls.Add(txtDiaChiGiao);
            Controls.Add(chkNgayGiao);
            Controls.Add(dtpNgayGiao);
            Controls.Add(lblGiamGia);
            Controls.Add(txtGiamGia);
            Controls.Add(lblPhanTram);
            Controls.Add(lblSec);
            Controls.Add(lblSanPham);
            Controls.Add(cb_SanPham);
            Controls.Add(lblSL);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThemSP);
            Controls.Add(btnXoaSP);
            Controls.Add(gridView);
            Controls.Add(lblTongTien);
            Controls.Add(btnTaoDon);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThoat);
            Name = "frmDatHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lập đơn hàng";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmDatHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
