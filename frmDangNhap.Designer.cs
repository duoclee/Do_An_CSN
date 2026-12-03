namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(420, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(40, 88);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập";
            lblTenDangNhap.TabIndex = 1;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Size = new Size(210, 25);
            txtTenDangNhap.Location = new Point(170, 85);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.TabIndex = 2;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(40, 128);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.TabIndex = 3;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Size = new Size(210, 25);
            txtMatKhau.Location = new Point(170, 125);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.TabIndex = 4;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.Location = new Point(170, 160);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.TabIndex = 5;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Size = new Size(110, 36);
            btnDangNhap.Location = new Point(95, 205);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.TabIndex = 6;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(110, 36);
            btnThoat.Location = new Point(220, 205);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 7;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDangNhap
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(420, 270);
            Controls.Add(lblTitle);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(chkHienMatKhau);
            Controls.Add(btnDangNhap);
            Controls.Add(btnThoat);
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
