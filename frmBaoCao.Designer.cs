namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblNam;
        private TextBox txtNam;
        private CheckBox chkTatCaNam;
        private Button btnBaoCaoQuy;
        private Button btnBaoCaoNam;
        private DataGridView gridView;
        private Label lblTong;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblNam = new Label();
            txtNam = new TextBox();
            chkTatCaNam = new CheckBox();
            btnBaoCaoQuy = new Button();
            btnBaoCaoNam = new Button();
            gridView = new DataGridView();
            lblTong = new Label();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DeepSkyBlue;
            lblTitle.Location = new Point(30, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(756, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📈THỐNG KÊ DOANH THU📉";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNam
            // 
            lblNam.AutoSize = true;
            lblNam.Location = new Point(30, 70);
            lblNam.Name = "lblNam";
            lblNam.Size = new Size(47, 23);
            lblNam.TabIndex = 1;
            lblNam.Text = "Năm";
            // 
            // txtNam
            // 
            txtNam.Location = new Point(80, 67);
            txtNam.Name = "txtNam";
            txtNam.Size = new Size(80, 30);
            txtNam.TabIndex = 2;
            // 
            // chkTatCaNam
            // 
            chkTatCaNam.AutoSize = true;
            chkTatCaNam.Location = new Point(175, 68);
            chkTatCaNam.Name = "chkTatCaNam";
            chkTatCaNam.Size = new Size(147, 27);
            chkTatCaNam.TabIndex = 3;
            chkTatCaNam.Text = "Tất cả các năm";
            chkTatCaNam.UseVisualStyleBackColor = true;
            chkTatCaNam.CheckedChanged += chkTatCaNam_CheckedChanged;
            // 
            // btnBaoCaoQuy
            // 
            btnBaoCaoQuy.Location = new Point(335, 63);
            btnBaoCaoQuy.Name = "btnBaoCaoQuy";
            btnBaoCaoQuy.Size = new Size(160, 32);
            btnBaoCaoQuy.TabIndex = 4;
            btnBaoCaoQuy.Text = "Báo cáo theo quý";
            btnBaoCaoQuy.UseVisualStyleBackColor = true;
            btnBaoCaoQuy.Click += btnBaoCaoQuy_Click;
            // 
            // btnBaoCaoNam
            // 
            btnBaoCaoNam.Location = new Point(505, 63);
            btnBaoCaoNam.Name = "btnBaoCaoNam";
            btnBaoCaoNam.Size = new Size(160, 32);
            btnBaoCaoNam.TabIndex = 5;
            btnBaoCaoNam.Text = "Báo cáo theo năm";
            btnBaoCaoNam.UseVisualStyleBackColor = true;
            btnBaoCaoNam.Click += btnBaoCaoNam_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.BackgroundColor = Color.White;
            gridView.ColumnHeadersHeight = 29;
            gridView.Location = new Point(30, 110);
            gridView.MultiSelect = false;
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.RowHeadersVisible = false;
            gridView.RowHeadersWidth = 51;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(756, 338);
            gridView.TabIndex = 6;
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTong.ForeColor = Color.Firebrick;
            lblTong.Location = new Point(30, 480);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(236, 28);
            lblTong.TabIndex = 7;
            lblTong.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(630, 480);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 34);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmBaoCao
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.canh_dong_lua_An_Nhut_5_1024x614;
            ClientSize = new Size(816, 548);
            Controls.Add(lblTitle);
            Controls.Add(lblNam);
            Controls.Add(txtNam);
            Controls.Add(chkTatCaNam);
            Controls.Add(btnBaoCaoQuy);
            Controls.Add(btnBaoCaoNam);
            Controls.Add(gridView);
            Controls.Add(lblTong);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            Name = "frmBaoCao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê doanh thu";
            Load += frmBaoCao_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
