namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNV;
        private TextBox txtMaNV;
        private Label lblHoTenNV;
        private TextBox txtHoTenNV;
        private Label lblGioiTinhNV;
        private ComboBox cbGioiTinhNV;
        private Label lblNgaySinhNV;
        private DateTimePicker dtpNgaySinhNV;
        private Label lblSoDienThoaiNV;
        private TextBox txtSoDienThoaiNV;
        private Label lblChucVuNV;
        private ComboBox cbChucVuNV;
        private Label lblTenDangNhapNV;
        private TextBox txtTenDangNhapNV;
        private Label lblMatKhauNV;
        private TextBox txtMatKhauNV;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnLoadGrid;
        private Button btnThoat;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView gridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaNV = new Label();
            txtMaNV = new TextBox();
            lblHoTenNV = new Label();
            txtHoTenNV = new TextBox();
            lblGioiTinhNV = new Label();
            cbGioiTinhNV = new ComboBox();
            lblNgaySinhNV = new Label();
            dtpNgaySinhNV = new DateTimePicker();
            lblSoDienThoaiNV = new Label();
            txtSoDienThoaiNV = new TextBox();
            lblChucVuNV = new Label();
            cbChucVuNV = new ComboBox();
            lblTenDangNhapNV = new Label();
            txtTenDangNhapNV = new TextBox();
            lblMatKhauNV = new Label();
            txtMatKhauNV = new TextBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnLoadGrid = new Button();
            btnThoat = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(900, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ NHÂN VIÊN";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(30, 73);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Text = "Mã nhân viên *";
            lblMaNV.TabIndex = 1;
            // 
            // txtMaNV
            // 
            txtMaNV.Size = new Size(250, 25);
            txtMaNV.Location = new Point(165, 70);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.TabIndex = 2;
            // 
            // lblHoTenNV
            // 
            lblHoTenNV.AutoSize = true;
            lblHoTenNV.Location = new Point(30, 111);
            lblHoTenNV.Name = "lblHoTenNV";
            lblHoTenNV.Text = "Họ tên *";
            lblHoTenNV.TabIndex = 3;
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Size = new Size(250, 25);
            txtHoTenNV.Location = new Point(165, 108);
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.TabIndex = 4;
            // 
            // lblGioiTinhNV
            // 
            lblGioiTinhNV.AutoSize = true;
            lblGioiTinhNV.Location = new Point(30, 149);
            lblGioiTinhNV.Name = "lblGioiTinhNV";
            lblGioiTinhNV.Text = "Giới tính *";
            lblGioiTinhNV.TabIndex = 5;
            // 
            // cbGioiTinhNV
            // 
            cbGioiTinhNV.Size = new Size(250, 25);
            cbGioiTinhNV.Location = new Point(165, 146);
            cbGioiTinhNV.Name = "cbGioiTinhNV";
            cbGioiTinhNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinhNV.FormattingEnabled = true;
            cbGioiTinhNV.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cbGioiTinhNV.TabIndex = 6;
            // 
            // lblNgaySinhNV
            // 
            lblNgaySinhNV.AutoSize = true;
            lblNgaySinhNV.Location = new Point(30, 187);
            lblNgaySinhNV.Name = "lblNgaySinhNV";
            lblNgaySinhNV.Text = "Ngày sinh *";
            lblNgaySinhNV.TabIndex = 7;
            // 
            // dtpNgaySinhNV
            // 
            dtpNgaySinhNV.Size = new Size(250, 25);
            dtpNgaySinhNV.Location = new Point(165, 184);
            dtpNgaySinhNV.Name = "dtpNgaySinhNV";
            dtpNgaySinhNV.Format = DateTimePickerFormat.Custom;
            dtpNgaySinhNV.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinhNV.TabIndex = 8;
            // 
            // lblSoDienThoaiNV
            // 
            lblSoDienThoaiNV.AutoSize = true;
            lblSoDienThoaiNV.Location = new Point(445, 73);
            lblSoDienThoaiNV.Name = "lblSoDienThoaiNV";
            lblSoDienThoaiNV.Text = "Điện thoại *";
            lblSoDienThoaiNV.TabIndex = 9;
            // 
            // txtSoDienThoaiNV
            // 
            txtSoDienThoaiNV.Size = new Size(250, 25);
            txtSoDienThoaiNV.Location = new Point(580, 70);
            txtSoDienThoaiNV.Name = "txtSoDienThoaiNV";
            txtSoDienThoaiNV.TabIndex = 10;
            // 
            // lblChucVuNV
            // 
            lblChucVuNV.AutoSize = true;
            lblChucVuNV.Location = new Point(445, 111);
            lblChucVuNV.Name = "lblChucVuNV";
            lblChucVuNV.Text = "Chức vụ *";
            lblChucVuNV.TabIndex = 11;
            // 
            // cbChucVuNV
            // 
            cbChucVuNV.Size = new Size(250, 25);
            cbChucVuNV.Location = new Point(580, 108);
            cbChucVuNV.Name = "cbChucVuNV";
            cbChucVuNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChucVuNV.FormattingEnabled = true;
            cbChucVuNV.Items.AddRange(new object[] { "Quản lý", "Nhân viên bán hàng", "Nhân viên kho" });
            cbChucVuNV.TabIndex = 12;
            // 
            // lblTenDangNhapNV
            // 
            lblTenDangNhapNV.AutoSize = true;
            lblTenDangNhapNV.Location = new Point(445, 149);
            lblTenDangNhapNV.Name = "lblTenDangNhapNV";
            lblTenDangNhapNV.Text = "Tên đăng nhập *";
            lblTenDangNhapNV.TabIndex = 13;
            // 
            // txtTenDangNhapNV
            // 
            txtTenDangNhapNV.Size = new Size(250, 25);
            txtTenDangNhapNV.Location = new Point(580, 146);
            txtTenDangNhapNV.Name = "txtTenDangNhapNV";
            txtTenDangNhapNV.TabIndex = 14;
            // 
            // lblMatKhauNV
            // 
            lblMatKhauNV.AutoSize = true;
            lblMatKhauNV.Location = new Point(445, 187);
            lblMatKhauNV.Name = "lblMatKhauNV";
            lblMatKhauNV.Text = "Mật khẩu *";
            lblMatKhauNV.TabIndex = 15;
            // 
            // txtMatKhauNV
            // 
            txtMatKhauNV.Size = new Size(250, 25);
            txtMatKhauNV.Location = new Point(580, 184);
            txtMatKhauNV.Name = "txtMatKhauNV";
            txtMatKhauNV.UseSystemPasswordChar = true;
            txtMatKhauNV.TabIndex = 16;
            // 
            // btnThem
            // 
            btnThem.Size = new Size(100, 32);
            btnThem.Location = new Point(30, 230);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TabIndex = 17;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Size = new Size(100, 32);
            btnLuu.Location = new Point(140, 230);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.TabIndex = 18;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Size = new Size(100, 32);
            btnXoa.Location = new Point(250, 230);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TabIndex = 19;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.Location = new Point(360, 230);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.TabIndex = 20;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(470, 230);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 21;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 281);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.TabIndex = 22;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Size = new Size(300, 25);
            txtTimKiem.Location = new Point(115, 278);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 23;
            // 
            // btnTim
            // 
            btnTim.Size = new Size(90, 30);
            btnTim.Location = new Point(425, 276);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TabIndex = 24;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(840, 230);
            gridView.Location = new Point(30, 318);
            gridView.Name = "gridView";
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.ReadOnly = true;
            gridView.MultiSelect = false;
            gridView.RowHeadersVisible = false;
            gridView.BackgroundColor = Color.White;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.TabIndex = 25;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhanVien
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 588);
            Controls.Add(lblTitle);
            Controls.Add(lblMaNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblHoTenNV);
            Controls.Add(txtHoTenNV);
            Controls.Add(lblGioiTinhNV);
            Controls.Add(cbGioiTinhNV);
            Controls.Add(lblNgaySinhNV);
            Controls.Add(dtpNgaySinhNV);
            Controls.Add(lblSoDienThoaiNV);
            Controls.Add(txtSoDienThoaiNV);
            Controls.Add(lblChucVuNV);
            Controls.Add(cbChucVuNV);
            Controls.Add(lblTenDangNhapNV);
            Controls.Add(txtTenDangNhapNV);
            Controls.Add(lblMatKhauNV);
            Controls.Add(txtMatKhauNV);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÂN VIÊN";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
