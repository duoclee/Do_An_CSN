namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmQuanLyDonHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblLoc;
        private ComboBox cb_LocTrangThai;
        private Button btnTaiLai;
        private DataGridView gridDonHang;
        private Label lblChiTiet;
        private DataGridView gridChiTiet;
        private Label lblTTTTMoi;
        private ComboBox cb_TTThanhToanMoi;
        private Label lblTTGHMoi;
        private ComboBox cb_TTGiaoHangMoi;
        private CheckBox chkNgayGiaoMoi;
        private DateTimePicker dtpNgayGiaoMoi;
        private Button btnCapNhat;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblLoc = new Label();
            cb_LocTrangThai = new ComboBox();
            btnTaiLai = new Button();
            gridDonHang = new DataGridView();
            lblChiTiet = new Label();
            gridChiTiet = new DataGridView();
            lblTTTTMoi = new Label();
            cb_TTThanhToanMoi = new ComboBox();
            lblTTGHMoi = new Label();
            cb_TTGiaoHangMoi = new ComboBox();
            chkNgayGiaoMoi = new CheckBox();
            dtpNgayGiaoMoi = new DateTimePicker();
            btnCapNhat = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridDonHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(1100, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Location = new Point(30, 68);
            lblLoc.Name = "lblLoc";
            lblLoc.Text = "Lọc theo trạng thái giao hàng";
            lblLoc.TabIndex = 1;
            // 
            // cb_LocTrangThai
            // 
            cb_LocTrangThai.Size = new Size(170, 25);
            cb_LocTrangThai.Location = new Point(250, 65);
            cb_LocTrangThai.Name = "cb_LocTrangThai";
            cb_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_LocTrangThai.FormattingEnabled = true;
            cb_LocTrangThai.Items.AddRange(new object[] { "Tất cả", "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy" });
            cb_LocTrangThai.TabIndex = 2;
            cb_LocTrangThai.SelectedIndexChanged += cb_LocTrangThai_SelectedIndexChanged;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Size = new Size(100, 30);
            btnTaiLai.Location = new Point(440, 62);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.TabIndex = 3;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // gridDonHang
            // 
            gridDonHang.Size = new Size(1040, 225);
            gridDonHang.Location = new Point(30, 105);
            gridDonHang.Name = "gridDonHang";
            gridDonHang.AllowUserToAddRows = false;
            gridDonHang.AllowUserToDeleteRows = false;
            gridDonHang.ReadOnly = true;
            gridDonHang.MultiSelect = false;
            gridDonHang.RowHeadersVisible = false;
            gridDonHang.BackgroundColor = Color.White;
            gridDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridDonHang.TabIndex = 4;
            gridDonHang.CellClick += gridDonHang_CellClick;
            // 
            // lblChiTiet
            // 
            lblChiTiet.AutoSize = true;
            lblChiTiet.Location = new Point(30, 342);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Text = "CHI TIẾT ĐƠN HÀNG";
            lblChiTiet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChiTiet.TabIndex = 5;
            // 
            // gridChiTiet
            // 
            gridChiTiet.Size = new Size(1040, 140);
            gridChiTiet.Location = new Point(30, 372);
            gridChiTiet.Name = "gridChiTiet";
            gridChiTiet.AllowUserToAddRows = false;
            gridChiTiet.AllowUserToDeleteRows = false;
            gridChiTiet.ReadOnly = true;
            gridChiTiet.MultiSelect = false;
            gridChiTiet.RowHeadersVisible = false;
            gridChiTiet.BackgroundColor = Color.White;
            gridChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridChiTiet.TabIndex = 6;
            // 
            // lblTTTTMoi
            // 
            lblTTTTMoi.AutoSize = true;
            lblTTTTMoi.Location = new Point(30, 533);
            lblTTTTMoi.Name = "lblTTTTMoi";
            lblTTTTMoi.Text = "TT thanh toán";
            lblTTTTMoi.TabIndex = 7;
            // 
            // cb_TTThanhToanMoi
            // 
            cb_TTThanhToanMoi.Size = new Size(170, 25);
            cb_TTThanhToanMoi.Location = new Point(140, 530);
            cb_TTThanhToanMoi.Name = "cb_TTThanhToanMoi";
            cb_TTThanhToanMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTThanhToanMoi.FormattingEnabled = true;
            cb_TTThanhToanMoi.Items.AddRange(new object[] { "Chưa thanh toán", "Đã thanh toán" });
            cb_TTThanhToanMoi.TabIndex = 8;
            // 
            // lblTTGHMoi
            // 
            lblTTGHMoi.AutoSize = true;
            lblTTGHMoi.Location = new Point(340, 533);
            lblTTGHMoi.Name = "lblTTGHMoi";
            lblTTGHMoi.Text = "TT giao hàng";
            lblTTGHMoi.TabIndex = 9;
            // 
            // cb_TTGiaoHangMoi
            // 
            cb_TTGiaoHangMoi.Size = new Size(150, 25);
            cb_TTGiaoHangMoi.Location = new Point(450, 530);
            cb_TTGiaoHangMoi.Name = "cb_TTGiaoHangMoi";
            cb_TTGiaoHangMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTGiaoHangMoi.FormattingEnabled = true;
            cb_TTGiaoHangMoi.Items.AddRange(new object[] { "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy" });
            cb_TTGiaoHangMoi.TabIndex = 10;
            // 
            // chkNgayGiaoMoi
            // 
            chkNgayGiaoMoi.Location = new Point(630, 532);
            chkNgayGiaoMoi.Name = "chkNgayGiaoMoi";
            chkNgayGiaoMoi.Text = "Ngày giao";
            chkNgayGiaoMoi.AutoSize = true;
            chkNgayGiaoMoi.UseVisualStyleBackColor = true;
            chkNgayGiaoMoi.TabIndex = 11;
            chkNgayGiaoMoi.CheckedChanged += chkNgayGiaoMoi_CheckedChanged;
            // 
            // dtpNgayGiaoMoi
            // 
            dtpNgayGiaoMoi.Size = new Size(150, 25);
            dtpNgayGiaoMoi.Location = new Point(740, 530);
            dtpNgayGiaoMoi.Name = "dtpNgayGiaoMoi";
            dtpNgayGiaoMoi.Format = DateTimePickerFormat.Custom;
            dtpNgayGiaoMoi.CustomFormat = "dd/MM/yyyy";
            dtpNgayGiaoMoi.Enabled = false;
            dtpNgayGiaoMoi.TabIndex = 12;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Size = new Size(170, 36);
            btnCapNhat.Location = new Point(30, 575);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Text = "Cập nhật trạng thái";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.TabIndex = 13;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 36);
            btnThoat.Location = new Point(210, 575);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 14;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmQuanLyDonHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 630);
            Controls.Add(lblTitle);
            Controls.Add(lblLoc);
            Controls.Add(cb_LocTrangThai);
            Controls.Add(btnTaiLai);
            Controls.Add(gridDonHang);
            Controls.Add(lblChiTiet);
            Controls.Add(gridChiTiet);
            Controls.Add(lblTTTTMoi);
            Controls.Add(cb_TTThanhToanMoi);
            Controls.Add(lblTTGHMoi);
            Controls.Add(cb_TTGiaoHangMoi);
            Controls.Add(chkNgayGiaoMoi);
            Controls.Add(dtpNgayGiaoMoi);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThoat);
            Name = "frmQuanLyDonHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đơn hàng";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmQuanLyDonHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridDonHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
