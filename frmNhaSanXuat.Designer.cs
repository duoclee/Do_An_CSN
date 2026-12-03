namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmNhaSanXuat
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNSX;
        private TextBox txtMaNSX;
        private Label lblTenNSX;
        private TextBox txtTenNSX;
        private Label lblQuocGia;
        private TextBox txtQuocGia;
        private Label lblDiaChiNSX;
        private TextBox txtDiaChiNSX;
        private Label lblSoDienThoaiNSX;
        private TextBox txtSoDienThoaiNSX;
        private Label lblEmailNSX;
        private TextBox txtEmailNSX;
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
            lblMaNSX = new Label();
            txtMaNSX = new TextBox();
            lblTenNSX = new Label();
            txtTenNSX = new TextBox();
            lblQuocGia = new Label();
            txtQuocGia = new TextBox();
            lblDiaChiNSX = new Label();
            txtDiaChiNSX = new TextBox();
            lblSoDienThoaiNSX = new Label();
            txtSoDienThoaiNSX = new TextBox();
            lblEmailNSX = new Label();
            txtEmailNSX = new TextBox();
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
            lblTitle.Text = "QUẢN LÝ NHÀ SẢN XUẤT";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaNSX
            // 
            lblMaNSX.AutoSize = true;
            lblMaNSX.Location = new Point(30, 73);
            lblMaNSX.Name = "lblMaNSX";
            lblMaNSX.Text = "Mã nhà sản xuất *";
            lblMaNSX.TabIndex = 1;
            // 
            // txtMaNSX
            // 
            txtMaNSX.Size = new Size(250, 25);
            txtMaNSX.Location = new Point(165, 70);
            txtMaNSX.Name = "txtMaNSX";
            txtMaNSX.TabIndex = 2;
            // 
            // lblTenNSX
            // 
            lblTenNSX.AutoSize = true;
            lblTenNSX.Location = new Point(30, 111);
            lblTenNSX.Name = "lblTenNSX";
            lblTenNSX.Text = "Tên nhà sản xuất *";
            lblTenNSX.TabIndex = 3;
            // 
            // txtTenNSX
            // 
            txtTenNSX.Size = new Size(250, 25);
            txtTenNSX.Location = new Point(165, 108);
            txtTenNSX.Name = "txtTenNSX";
            txtTenNSX.TabIndex = 4;
            // 
            // lblQuocGia
            // 
            lblQuocGia.AutoSize = true;
            lblQuocGia.Location = new Point(30, 149);
            lblQuocGia.Name = "lblQuocGia";
            lblQuocGia.Text = "Quốc gia *";
            lblQuocGia.TabIndex = 5;
            // 
            // txtQuocGia
            // 
            txtQuocGia.Size = new Size(250, 25);
            txtQuocGia.Location = new Point(165, 146);
            txtQuocGia.Name = "txtQuocGia";
            txtQuocGia.TabIndex = 6;
            // 
            // lblDiaChiNSX
            // 
            lblDiaChiNSX.AutoSize = true;
            lblDiaChiNSX.Location = new Point(30, 187);
            lblDiaChiNSX.Name = "lblDiaChiNSX";
            lblDiaChiNSX.Text = "Địa chỉ *";
            lblDiaChiNSX.TabIndex = 7;
            // 
            // txtDiaChiNSX
            // 
            txtDiaChiNSX.Size = new Size(250, 25);
            txtDiaChiNSX.Location = new Point(165, 184);
            txtDiaChiNSX.Name = "txtDiaChiNSX";
            txtDiaChiNSX.TabIndex = 8;
            // 
            // lblSoDienThoaiNSX
            // 
            lblSoDienThoaiNSX.AutoSize = true;
            lblSoDienThoaiNSX.Location = new Point(30, 225);
            lblSoDienThoaiNSX.Name = "lblSoDienThoaiNSX";
            lblSoDienThoaiNSX.Text = "Điện thoại *";
            lblSoDienThoaiNSX.TabIndex = 9;
            // 
            // txtSoDienThoaiNSX
            // 
            txtSoDienThoaiNSX.Size = new Size(250, 25);
            txtSoDienThoaiNSX.Location = new Point(165, 222);
            txtSoDienThoaiNSX.Name = "txtSoDienThoaiNSX";
            txtSoDienThoaiNSX.TabIndex = 10;
            // 
            // lblEmailNSX
            // 
            lblEmailNSX.AutoSize = true;
            lblEmailNSX.Location = new Point(30, 263);
            lblEmailNSX.Name = "lblEmailNSX";
            lblEmailNSX.Text = "Email";
            lblEmailNSX.TabIndex = 11;
            // 
            // txtEmailNSX
            // 
            txtEmailNSX.Size = new Size(250, 25);
            txtEmailNSX.Location = new Point(165, 260);
            txtEmailNSX.Name = "txtEmailNSX";
            txtEmailNSX.TabIndex = 12;
            // 
            // btnThem
            // 
            btnThem.Size = new Size(100, 32);
            btnThem.Location = new Point(30, 306);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.TabIndex = 13;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Size = new Size(100, 32);
            btnLuu.Location = new Point(140, 306);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.TabIndex = 14;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Size = new Size(100, 32);
            btnXoa.Location = new Point(250, 306);
            btnXoa.Name = "btnXoa";
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.TabIndex = 15;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.Location = new Point(360, 306);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.TabIndex = 16;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(470, 306);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 17;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 357);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.TabIndex = 18;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Size = new Size(300, 25);
            txtTimKiem.Location = new Point(115, 354);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 19;
            // 
            // btnTim
            // 
            btnTim.Size = new Size(90, 30);
            btnTim.Location = new Point(425, 352);
            btnTim.Name = "btnTim";
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.TabIndex = 20;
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
            gridView.TabIndex = 21;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhaSanXuat
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 664);
            Controls.Add(lblTitle);
            Controls.Add(lblMaNSX);
            Controls.Add(txtMaNSX);
            Controls.Add(lblTenNSX);
            Controls.Add(txtTenNSX);
            Controls.Add(lblQuocGia);
            Controls.Add(txtQuocGia);
            Controls.Add(lblDiaChiNSX);
            Controls.Add(txtDiaChiNSX);
            Controls.Add(lblSoDienThoaiNSX);
            Controls.Add(txtSoDienThoaiNSX);
            Controls.Add(lblEmailNSX);
            Controls.Add(txtEmailNSX);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmNhaSanXuat";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÀ SẢN XUẤT";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmNhaSanXuat_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
