namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmNhapSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSanPham;
        private ComboBox cb_SanPham;
        private Label lblSoLuongNhap;
        private TextBox txtSoLuongNhap;
        private Button btnNhapKho;
        private Button btnThoat;
        private DataGridView gridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSanPham = new Label();
            cb_SanPham = new ComboBox();
            lblSoLuongNhap = new Label();
            txtSoLuongNhap = new TextBox();
            btnNhapKho = new Button();
            btnThoat = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(760, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "NHẬP KHO SẢN PHẨM";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(30, 73);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Text = "Sản phẩm";
            lblSanPham.TabIndex = 1;
            // 
            // cb_SanPham
            // 
            cb_SanPham.Size = new Size(330, 25);
            cb_SanPham.Location = new Point(160, 70);
            cb_SanPham.Name = "cb_SanPham";
            cb_SanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_SanPham.FormattingEnabled = true;
            cb_SanPham.TabIndex = 2;
            // 
            // lblSoLuongNhap
            // 
            lblSoLuongNhap.AutoSize = true;
            lblSoLuongNhap.Location = new Point(30, 113);
            lblSoLuongNhap.Name = "lblSoLuongNhap";
            lblSoLuongNhap.Text = "Số lượng nhập";
            lblSoLuongNhap.TabIndex = 3;
            // 
            // txtSoLuongNhap
            // 
            txtSoLuongNhap.Size = new Size(120, 25);
            txtSoLuongNhap.Location = new Point(160, 110);
            txtSoLuongNhap.Name = "txtSoLuongNhap";
            txtSoLuongNhap.TabIndex = 4;
            // 
            // btnNhapKho
            // 
            btnNhapKho.Size = new Size(120, 32);
            btnNhapKho.Location = new Point(300, 106);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Text = "Nhập kho";
            btnNhapKho.UseVisualStyleBackColor = true;
            btnNhapKho.TabIndex = 5;
            btnNhapKho.Click += btnNhapKho_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(100, 32);
            btnThoat.Location = new Point(430, 106);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 6;
            btnThoat.Click += btnThoat_Click;
            // 
            // gridView
            // 
            gridView.Size = new Size(700, 300);
            gridView.Location = new Point(30, 160);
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
            gridView.TabIndex = 7;
            // 
            // frmNhapSanPham
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(760, 490);
            Controls.Add(lblTitle);
            Controls.Add(lblSanPham);
            Controls.Add(cb_SanPham);
            Controls.Add(lblSoLuongNhap);
            Controls.Add(txtSoLuongNhap);
            Controls.Add(btnNhapKho);
            Controls.Add(btnThoat);
            Controls.Add(gridView);
            Name = "frmNhapSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập kho sản phẩm";
            FormBorderStyle = FormBorderStyle.Sizable;
            Load += frmNhapSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
