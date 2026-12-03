namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmNhomSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNhom;
        private TextBox txtMaNhom;
        private Label lblTenNhom;
        private TextBox txtTenNhom;
        private Label lblMoTa;
        private TextBox txtMoTa;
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
            lblMaNhom = new Label();
            txtMaNhom = new TextBox();
            lblTenNhom = new Label();
            txtTenNhom = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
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
            lblTitle.Text = "QUẢN LÝ NHÓM SẢN PHẨM";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaNhom
            // 
            lblMaNhom.AutoSize = true;
            lblMaNhom.Location = new Point(30, 73);
            lblMaNhom.Name = "lblMaNhom";
            lblMaNhom.Text = "Mã nhóm *";
            lblMaNhom.TabIndex = 1;
            // 
            // txtMaNhom
            // 
            txtMaNhom.Size = new Size(250, 25);
            txtMaNhom.Location = new Point(165, 70);
            txtMaNhom.Name = "txtMaNhom";
            txtMaNhom.TabIndex = 2;
            // 
            // lblTenNhom
            // 
            lblTenNhom.AutoSize = true;
            lblTenNhom.Location = new Point(30, 111);
            lblTenNhom.Name = "lblTenNhom";
            lblTenNhom.Text = "Tên nhóm *";
            lblTenNhom.TabIndex = 3;
            // 
            // txtTenNhom
            // 
            txtTenNhom.Size = new Size(250, 25);
            txtTenNhom.Location = new Point(165, 108);
            txtTenNhom.Name = "txtTenNhom";
            txtTenNhom.TabIndex = 4;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(30, 149);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "Mô tả";
            lblMoTa.TabIndex = 5;
            // 
            // txtMoTa
            // 
            txtMoTa.Size = new Size(250, 58);
            txtMoTa.Location = new Point(165, 146);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Multiline = true;
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.TabIndex = 6;
            // 
            // btnThem
            // 
            btnThem.Size = new Size(100, 32);
            btnThem.Location = new Point(30, 224);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TabIndex = 7;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Size = new Size(100, 32);
            btnLuu.Location = new Point(140, 224);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.TabIndex = 8;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Size = new Size(100, 32);
            btnXoa.Location = new Point(250, 224);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TabIndex = 9;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.Location = new Point(360, 224);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.TabIndex = 10;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(470, 224);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 11;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 275);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.TabIndex = 12;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Size = new Size(300, 25);
            txtTimKiem.Location = new Point(115, 272);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 13;
            // 
            // btnTim
            // 
            btnTim.Size = new Size(90, 30);
            btnTim.Location = new Point(425, 270);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TabIndex = 14;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(840, 230);
            gridView.Location = new Point(30, 312);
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
            gridView.TabIndex = 15;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhomSanPham
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 582);
            Controls.Add(lblTitle);
            Controls.Add(lblMaNhom);
            Controls.Add(txtMaNhom);
            Controls.Add(lblTenNhom);
            Controls.Add(txtTenNhom);
            Controls.Add(lblMoTa);
            Controls.Add(txtMoTa);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmNhomSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÓM SẢN PHẨM";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmNhomSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
