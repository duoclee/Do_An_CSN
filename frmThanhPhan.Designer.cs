namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmThanhPhan
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaTP;
        private TextBox txtMaTP;
        private Label lblTenThanhPhan;
        private TextBox txtTenThanhPhan;
        private Label lblMoTaTP;
        private TextBox txtMoTaTP;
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
            lblMaTP = new Label();
            txtMaTP = new TextBox();
            lblTenThanhPhan = new Label();
            txtTenThanhPhan = new TextBox();
            lblMoTaTP = new Label();
            txtMoTaTP = new TextBox();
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
            lblTitle.Text = "QUẢN LÝ THÀNH PHẦN";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblMaTP
            // 
            lblMaTP.AutoSize = true;
            lblMaTP.Location = new Point(30, 73);
            lblMaTP.Name = "lblMaTP";
            lblMaTP.Text = "Mã thành phần *";
            lblMaTP.TabIndex = 1;
            // 
            // txtMaTP
            // 
            txtMaTP.Size = new Size(250, 25);
            txtMaTP.Location = new Point(165, 70);
            txtMaTP.Name = "txtMaTP";
            txtMaTP.TabIndex = 2;
            // 
            // lblTenThanhPhan
            // 
            lblTenThanhPhan.AutoSize = true;
            lblTenThanhPhan.Location = new Point(30, 111);
            lblTenThanhPhan.Name = "lblTenThanhPhan";
            lblTenThanhPhan.Text = "Tên thành phần *";
            lblTenThanhPhan.TabIndex = 3;
            // 
            // txtTenThanhPhan
            // 
            txtTenThanhPhan.Size = new Size(250, 25);
            txtTenThanhPhan.Location = new Point(165, 108);
            txtTenThanhPhan.Name = "txtTenThanhPhan";
            txtTenThanhPhan.TabIndex = 4;
            // 
            // lblMoTaTP
            // 
            lblMoTaTP.AutoSize = true;
            lblMoTaTP.Location = new Point(30, 149);
            lblMoTaTP.Name = "lblMoTaTP";
            lblMoTaTP.Text = "Mô tả";
            lblMoTaTP.TabIndex = 5;
            // 
            // txtMoTaTP
            // 
            txtMoTaTP.Size = new Size(250, 58);
            txtMoTaTP.Location = new Point(165, 146);
            txtMoTaTP.Name = "txtMoTaTP";
            txtMoTaTP.Multiline = true;
            txtMoTaTP.ScrollBars = ScrollBars.Vertical;
            txtMoTaTP.TabIndex = 6;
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
            // frmThanhPhan
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(900, 582);
            Controls.Add(lblTitle);
            Controls.Add(lblMaTP);
            Controls.Add(txtMaTP);
            Controls.Add(lblTenThanhPhan);
            Controls.Add(txtTenThanhPhan);
            Controls.Add(lblMoTaTP);
            Controls.Add(txtMoTaTP);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Name = "frmThanhPhan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ THÀNH PHẦN";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmThanhPhan_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
