namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmKhachHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaKH;
        private TextBox txtMaKH;
        private Label lblTenKH;
        private TextBox txtTenKH;
        private Label lblSoDienThoaiKH;
        private TextBox txtSoDienThoaiKH;
        private Label lblEmailKH;
        private TextBox txtEmailKH;
        private Label lblDiaChiKH;
        private TextBox txtDiaChiKH;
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
            lblMaKH = new Label();
            txtMaKH = new TextBox();
            lblTenKH = new Label();
            txtTenKH = new TextBox();
            lblSoDienThoaiKH = new Label();
            txtSoDienThoaiKH = new TextBox();
            lblEmailKH = new Label();
            txtEmailKH = new TextBox();
            lblDiaChiKH = new Label();
            txtDiaChiKH = new TextBox();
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
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(30, 73);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Text = "Mã khách hàng *";
            lblMaKH.TabIndex = 1;
            // 
            // txtMaKH
            // 
            txtMaKH.Size = new Size(250, 25);
            txtMaKH.Location = new Point(165, 70);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.TabIndex = 2;
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Location = new Point(30, 111);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Text = "Tên khách hàng *";
            lblTenKH.TabIndex = 3;
            // 
            // txtTenKH
            // 
            txtTenKH.Size = new Size(250, 25);
            txtTenKH.Location = new Point(165, 108);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.TabIndex = 4;
            // 
            // lblSoDienThoaiKH
            // 
            lblSoDienThoaiKH.AutoSize = true;
            lblSoDienThoaiKH.Location = new Point(30, 149);
            lblSoDienThoaiKH.Name = "lblSoDienThoaiKH";
            lblSoDienThoaiKH.Text = "Điện thoại *";
            lblSoDienThoaiKH.TabIndex = 5;
            // 
            // txtSoDienThoaiKH
            // 
            txtSoDienThoaiKH.Size = new Size(250, 25);
            txtSoDienThoaiKH.Location = new Point(165, 146);
            txtSoDienThoaiKH.Name = "txtSoDienThoaiKH";
            txtSoDienThoaiKH.TabIndex = 6;
            // 
            // lblEmailKH
            // 
            lblEmailKH.AutoSize = true;
            lblEmailKH.Location = new Point(30, 187);
            lblEmailKH.Name = "lblEmailKH";
            lblEmailKH.Text = "Email";
            lblEmailKH.TabIndex = 7;
            // 
            // txtEmailKH
            // 
            txtEmailKH.Size = new Size(250, 25);
            txtEmailKH.Location = new Point(165, 184);
            txtEmailKH.Name = "txtEmailKH";
            txtEmailKH.TabIndex = 8;
            // 
            // lblDiaChiKH
            // 
            lblDiaChiKH.AutoSize = true;
            lblDiaChiKH.Location = new Point(30, 225);
            lblDiaChiKH.Name = "lblDiaChiKH";
            lblDiaChiKH.Text = "Địa chỉ *";
            lblDiaChiKH.TabIndex = 9;
            // 
            // txtDiaChiKH
            // 
            txtDiaChiKH.Size = new Size(250, 58);
            txtDiaChiKH.Location = new Point(165, 222);
            txtDiaChiKH.Name = "txtDiaChiKH";
            txtDiaChiKH.Multiline = true;
            txtDiaChiKH.ScrollBars = ScrollBars.Vertical;
            txtDiaChiKH.TabIndex = 10;
            // 
            // btnThem
            // 
            btnThem.Size = new Size(100, 32);
            btnThem.Location = new Point(30, 300);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TabIndex = 11;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Size = new Size(100, 32);
            btnLuu.Location = new Point(140, 300);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.TabIndex = 12;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Size = new Size(100, 32);
            btnXoa.Location = new Point(250, 300);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TabIndex = 13;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.Location = new Point(360, 300);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.TabIndex = 14;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(470, 300);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 15;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 351);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.TabIndex = 16;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Size = new Size(300, 25);
            txtTimKiem.Location = new Point(115, 348);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 17;
            // 
            // btnTim
            // 
            btnTim.Size = new Size(90, 30);
            btnTim.Location = new Point(425, 346);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TabIndex = 18;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(840, 230);
            gridView.Location = new Point(30, 388);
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
            gridView.TabIndex = 19;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmKhachHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 658);
            Controls.Add(lblTitle);
            Controls.Add(lblMaKH);
            Controls.Add(txtMaKH);
            Controls.Add(lblTenKH);
            Controls.Add(txtTenKH);
            Controls.Add(lblSoDienThoaiKH);
            Controls.Add(txtSoDienThoaiKH);
            Controls.Add(lblEmailKH);
            Controls.Add(txtEmailKH);
            Controls.Add(lblDiaChiKH);
            Controls.Add(txtDiaChiKH);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ KHÁCH HÀNG";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
