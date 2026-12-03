namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaSP;
        private TextBox txtMaSP;
        private Label lblTenSP;
        private TextBox txtTenSP;
        private Label lblDonViTinh;
        private TextBox txtDonViTinh;
        private Label lblQuyCach;
        private TextBox txtQuyCach;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblSoLuongTon;
        private TextBox txtSoLuongTon;
        private Label lblNgaySanXuat;
        private DateTimePicker dtpNgaySanXuat;
        private Label lblHanSuDung;
        private DateTimePicker dtpHanSuDung;
        private Label lblMaNhom;
        private ComboBox cbMaNhom;
        private Label lblMaNSX;
        private ComboBox cbMaNSX;
        private Label lblMoTaSP;
        private TextBox txtMoTaSP;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnLienKet;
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
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblTenSP = new Label();
            txtTenSP = new TextBox();
            lblDonViTinh = new Label();
            txtDonViTinh = new TextBox();
            lblQuyCach = new Label();
            txtQuyCach = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            lblSoLuongTon = new Label();
            txtSoLuongTon = new TextBox();
            lblNgaySanXuat = new Label();
            dtpNgaySanXuat = new DateTimePicker();
            lblHanSuDung = new Label();
            dtpHanSuDung = new DateTimePicker();
            lblMaNhom = new Label();
            cbMaNhom = new ComboBox();
            lblMaNSX = new Label();
            cbMaNSX = new ComboBox();
            lblMoTaSP = new Label();
            txtMoTaSP = new TextBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnLienKet = new Button();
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
            lblTitle.Text = "QUẢN LÝ SẢN PHẨM";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(30, 73);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Text = "Mã sản phẩm *";
            lblMaSP.TabIndex = 1;
            // 
            // txtMaSP
            // 
            txtMaSP.Size = new Size(250, 25);
            txtMaSP.Location = new Point(165, 70);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.TabIndex = 2;
            // 
            // lblTenSP
            // 
            lblTenSP.AutoSize = true;
            lblTenSP.Location = new Point(30, 111);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Text = "Tên sản phẩm *";
            lblTenSP.TabIndex = 3;
            // 
            // txtTenSP
            // 
            txtTenSP.Size = new Size(250, 25);
            txtTenSP.Location = new Point(165, 108);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.TabIndex = 4;
            // 
            // lblDonViTinh
            // 
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(30, 149);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Text = "Đơn vị tính *";
            lblDonViTinh.TabIndex = 5;
            // 
            // txtDonViTinh
            // 
            txtDonViTinh.Size = new Size(250, 25);
            txtDonViTinh.Location = new Point(165, 146);
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.TabIndex = 6;
            // 
            // lblQuyCach
            // 
            lblQuyCach.AutoSize = true;
            lblQuyCach.Location = new Point(30, 187);
            lblQuyCach.Name = "lblQuyCach";
            lblQuyCach.Text = "Quy cách *";
            lblQuyCach.TabIndex = 7;
            // 
            // txtQuyCach
            // 
            txtQuyCach.Size = new Size(250, 25);
            txtQuyCach.Location = new Point(165, 184);
            txtQuyCach.Name = "txtQuyCach";
            txtQuyCach.TabIndex = 8;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(30, 225);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Text = "Đơn giá (VNĐ) *";
            lblDonGia.TabIndex = 9;
            // 
            // txtDonGia
            // 
            txtDonGia.Size = new Size(250, 25);
            txtDonGia.Location = new Point(165, 222);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.TabIndex = 10;
            // 
            // lblSoLuongTon
            // 
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Location = new Point(30, 263);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Text = "Số lượng tồn *";
            lblSoLuongTon.TabIndex = 11;
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.Size = new Size(250, 25);
            txtSoLuongTon.Location = new Point(165, 260);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.TabIndex = 12;
            // 
            // lblNgaySanXuat
            // 
            lblNgaySanXuat.AutoSize = true;
            lblNgaySanXuat.Location = new Point(445, 73);
            lblNgaySanXuat.Name = "lblNgaySanXuat";
            lblNgaySanXuat.Text = "Ngày sản xuất *";
            lblNgaySanXuat.TabIndex = 13;
            // 
            // dtpNgaySanXuat
            // 
            dtpNgaySanXuat.Size = new Size(250, 25);
            dtpNgaySanXuat.Location = new Point(580, 70);
            dtpNgaySanXuat.Name = "dtpNgaySanXuat";
            dtpNgaySanXuat.Format = DateTimePickerFormat.Custom;
            dtpNgaySanXuat.CustomFormat = "dd/MM/yyyy";
            dtpNgaySanXuat.TabIndex = 14;
            // 
            // lblHanSuDung
            // 
            lblHanSuDung.AutoSize = true;
            lblHanSuDung.Location = new Point(445, 111);
            lblHanSuDung.Name = "lblHanSuDung";
            lblHanSuDung.Text = "Hạn sử dụng *";
            lblHanSuDung.TabIndex = 15;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Size = new Size(250, 25);
            dtpHanSuDung.Location = new Point(580, 108);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.Format = DateTimePickerFormat.Custom;
            dtpHanSuDung.CustomFormat = "dd/MM/yyyy";
            dtpHanSuDung.TabIndex = 16;
            // 
            // lblMaNhom
            // 
            lblMaNhom.AutoSize = true;
            lblMaNhom.Location = new Point(445, 149);
            lblMaNhom.Name = "lblMaNhom";
            lblMaNhom.Text = "Nhóm sản phẩm *";
            lblMaNhom.TabIndex = 17;
            // 
            // cbMaNhom
            // 
            cbMaNhom.Size = new Size(250, 25);
            cbMaNhom.Location = new Point(580, 146);
            cbMaNhom.Name = "cbMaNhom";
            cbMaNhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaNhom.FormattingEnabled = true;
            cbMaNhom.TabIndex = 18;
            // 
            // lblMaNSX
            // 
            lblMaNSX.AutoSize = true;
            lblMaNSX.Location = new Point(445, 187);
            lblMaNSX.Name = "lblMaNSX";
            lblMaNSX.Text = "Nhà sản xuất *";
            lblMaNSX.TabIndex = 19;
            // 
            // cbMaNSX
            // 
            cbMaNSX.Size = new Size(250, 25);
            cbMaNSX.Location = new Point(580, 184);
            cbMaNSX.Name = "cbMaNSX";
            cbMaNSX.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMaNSX.FormattingEnabled = true;
            cbMaNSX.TabIndex = 20;
            // 
            // lblMoTaSP
            // 
            lblMoTaSP.AutoSize = true;
            lblMoTaSP.Location = new Point(445, 225);
            lblMoTaSP.Name = "lblMoTaSP";
            lblMoTaSP.Text = "Mô tả";
            lblMoTaSP.TabIndex = 21;
            // 
            // txtMoTaSP
            // 
            txtMoTaSP.Size = new Size(250, 58);
            txtMoTaSP.Location = new Point(580, 222);
            txtMoTaSP.Name = "txtMoTaSP";
            txtMoTaSP.Multiline = true;
            txtMoTaSP.ScrollBars = ScrollBars.Vertical;
            txtMoTaSP.TabIndex = 22;
            // 
            // btnThem
            // 
            btnThem.Size = new Size(100, 32);
            btnThem.Location = new Point(30, 306);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TabIndex = 23;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Size = new Size(100, 32);
            btnLuu.Location = new Point(140, 306);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.TabIndex = 24;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Size = new Size(100, 32);
            btnXoa.Location = new Point(250, 306);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TabIndex = 25;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLienKet
            // 
            btnLienKet.Size = new Size(190, 32);
            btnLienKet.Location = new Point(360, 306);
            btnLienKet.Name = "btnLienKet";
            btnLienKet.Text = "Thành phần && Cây trồng";
            btnLienKet.UseVisualStyleBackColor = true;
            btnLienKet.TabIndex = 26;
            btnLienKet.Click += btnLienKet_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.Location = new Point(560, 306);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.TabIndex = 27;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(670, 306);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 28;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 357);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.TabIndex = 29;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Size = new Size(300, 25);
            txtTimKiem.Location = new Point(115, 354);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 30;
            // 
            // btnTim
            // 
            btnTim.Size = new Size(90, 30);
            btnTim.Location = new Point(425, 352);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TabIndex = 31;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(840, 230);
            gridView.Location = new Point(30, 394);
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
            gridView.TabIndex = 32;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmSanPham
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 664);
            Controls.Add(lblTitle);
            Controls.Add(lblMaSP);
            Controls.Add(txtMaSP);
            Controls.Add(lblTenSP);
            Controls.Add(txtTenSP);
            Controls.Add(lblDonViTinh);
            Controls.Add(txtDonViTinh);
            Controls.Add(lblQuyCach);
            Controls.Add(txtQuyCach);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(lblSoLuongTon);
            Controls.Add(txtSoLuongTon);
            Controls.Add(lblNgaySanXuat);
            Controls.Add(dtpNgaySanXuat);
            Controls.Add(lblHanSuDung);
            Controls.Add(dtpHanSuDung);
            Controls.Add(lblMaNhom);
            Controls.Add(cbMaNhom);
            Controls.Add(lblMaNSX);
            Controls.Add(cbMaNSX);
            Controls.Add(lblMoTaSP);
            Controls.Add(txtMoTaSP);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLienKet);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ SẢN PHẨM";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
