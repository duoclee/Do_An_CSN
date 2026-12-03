namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmCayTrong
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaCT;
        private TextBox txtMaCT;
        private Label lblTenCayTrong;
        private TextBox txtTenCayTrong;
        private Label lblLoaiCayTrong;
        private TextBox txtLoaiCayTrong;
        private Label lblMoTaCT;
        private TextBox txtMoTaCT;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCayTrong));
            lblTitle = new Label();
            lblMaCT = new Label();
            txtMaCT = new TextBox();
            lblTenCayTrong = new Label();
            txtTenCayTrong = new TextBox();
            lblLoaiCayTrong = new Label();
            txtLoaiCayTrong = new TextBox();
            lblMoTaCT = new Label();
            txtMoTaCT = new TextBox();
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
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(900, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🌾QUẢN LÝ CÂY TRỒNG🌾";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMaCT
            // 
            lblMaCT.AutoSize = true;
            lblMaCT.Location = new Point(30, 73);
            lblMaCT.Name = "lblMaCT";
            lblMaCT.Size = new Size(123, 23);
            lblMaCT.TabIndex = 1;
            lblMaCT.Text = "Mã cây trồng *";
            // 
            // txtMaCT
            // 
            txtMaCT.Location = new Point(165, 70);
            txtMaCT.Name = "txtMaCT";
            txtMaCT.Size = new Size(250, 30);
            txtMaCT.TabIndex = 2;
            // 
            // lblTenCayTrong
            // 
            lblTenCayTrong.AutoSize = true;
            lblTenCayTrong.Location = new Point(30, 111);
            lblTenCayTrong.Name = "lblTenCayTrong";
            lblTenCayTrong.Size = new Size(125, 23);
            lblTenCayTrong.TabIndex = 3;
            lblTenCayTrong.Text = "Tên cây trồng *";
            // 
            // txtTenCayTrong
            // 
            txtTenCayTrong.Location = new Point(165, 108);
            txtTenCayTrong.Name = "txtTenCayTrong";
            txtTenCayTrong.Size = new Size(250, 30);
            txtTenCayTrong.TabIndex = 4;
            // 
            // lblLoaiCayTrong
            // 
            lblLoaiCayTrong.AutoSize = true;
            lblLoaiCayTrong.Location = new Point(30, 149);
            lblLoaiCayTrong.Name = "lblLoaiCayTrong";
            lblLoaiCayTrong.Size = new Size(130, 23);
            lblLoaiCayTrong.TabIndex = 5;
            lblLoaiCayTrong.Text = "Loại cây trồng *";
            // 
            // txtLoaiCayTrong
            // 
            txtLoaiCayTrong.Location = new Point(165, 146);
            txtLoaiCayTrong.Name = "txtLoaiCayTrong";
            txtLoaiCayTrong.Size = new Size(250, 30);
            txtLoaiCayTrong.TabIndex = 6;
            // 
            // lblMoTaCT
            // 
            lblMoTaCT.AutoSize = true;
            lblMoTaCT.Location = new Point(30, 187);
            lblMoTaCT.Name = "lblMoTaCT";
            lblMoTaCT.Size = new Size(55, 23);
            lblMoTaCT.TabIndex = 7;
            lblMoTaCT.Text = "Mô tả";
            // 
            // txtMoTaCT
            // 
            txtMoTaCT.Location = new Point(165, 184);
            txtMoTaCT.Multiline = true;
            txtMoTaCT.Name = "txtMoTaCT";
            txtMoTaCT.ScrollBars = ScrollBars.Vertical;
            txtMoTaCT.Size = new Size(250, 58);
            txtMoTaCT.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(30, 262);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 32);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(140, 262);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 32);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(250, 262);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 32);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Location = new Point(360, 262);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.TabIndex = 12;
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(470, 262);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 32);
            btnThoat.TabIndex = 13;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 313);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(83, 23);
            lblTimKiem.TabIndex = 14;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(115, 310);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(300, 30);
            txtTimKiem.TabIndex = 15;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(425, 308);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 30);
            btnTim.TabIndex = 16;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridView.BackgroundColor = Color.White;
            gridView.ColumnHeadersHeight = 29;
            gridView.Location = new Point(30, 350);
            gridView.MultiSelect = false;
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.RowHeadersVisible = false;
            gridView.RowHeadersWidth = 51;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(803, 230);
            gridView.TabIndex = 17;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmCayTrong
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(863, 620);
            Controls.Add(lblTitle);
            Controls.Add(lblMaCT);
            Controls.Add(txtMaCT);
            Controls.Add(lblTenCayTrong);
            Controls.Add(txtTenCayTrong);
            Controls.Add(lblLoaiCayTrong);
            Controls.Add(txtLoaiCayTrong);
            Controls.Add(lblMoTaCT);
            Controls.Add(txtMoTaCT);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Font = new Font("Segoe UI", 10F);
            Name = "frmCayTrong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ CÂY TRỒNG";
            Load += frmCayTrong_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
