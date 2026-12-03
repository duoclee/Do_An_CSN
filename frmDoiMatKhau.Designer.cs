namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhauCu;
        private TextBox txtMatKhauCu;
        private Label lblMatKhauMoi;
        private TextBox txtMatKhauMoi;
        private Label lblXacNhan;
        private TextBox txtXacNhan;
        private Button btnCapNhat;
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
            lblMatKhauCu = new Label();
            txtMatKhauCu = new TextBox();
            lblMatKhauMoi = new Label();
            txtMatKhauMoi = new TextBox();
            lblXacNhan = new Label();
            txtXacNhan = new TextBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(430, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ĐỔI MẬT KHẨU";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.TabIndex = 0;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(30, 73);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập";
            lblTenDangNhap.TabIndex = 1;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Size = new Size(210, 25);
            txtTenDangNhap.Location = new Point(180, 70);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.TabIndex = 2;
            // 
            // lblMatKhauCu
            // 
            lblMatKhauCu.AutoSize = true;
            lblMatKhauCu.Location = new Point(30, 113);
            lblMatKhauCu.Name = "lblMatKhauCu";
            lblMatKhauCu.Text = "Mật khẩu cũ";
            lblMatKhauCu.TabIndex = 3;
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Size = new Size(210, 25);
            txtMatKhauCu.Location = new Point(180, 110);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.UseSystemPasswordChar = true;
            txtMatKhauCu.TabIndex = 4;
            // 
            // lblMatKhauMoi
            // 
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Location = new Point(30, 153);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Text = "Mật khẩu mới";
            lblMatKhauMoi.TabIndex = 5;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Size = new Size(210, 25);
            txtMatKhauMoi.Location = new Point(180, 150);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.UseSystemPasswordChar = true;
            txtMatKhauMoi.TabIndex = 6;
            // 
            // lblXacNhan
            // 
            lblXacNhan.AutoSize = true;
            lblXacNhan.Location = new Point(30, 193);
            lblXacNhan.Name = "lblXacNhan";
            lblXacNhan.Text = "Xác nhận mật khẩu";
            lblXacNhan.TabIndex = 7;
            // 
            // txtXacNhan
            // 
            txtXacNhan.Size = new Size(210, 25);
            txtXacNhan.Location = new Point(180, 190);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.UseSystemPasswordChar = true;
            txtXacNhan.TabIndex = 8;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Size = new Size(110, 36);
            btnCapNhat.Location = new Point(100, 240);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.TabIndex = 9;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(110, 36);
            btnThoat.Location = new Point(225, 240);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 10;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(430, 300);
            Controls.Add(lblTitle);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhauCu);
            Controls.Add(txtMatKhauCu);
            Controls.Add(lblMatKhauMoi);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(lblXacNhan);
            Controls.Add(txtXacNhan);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThoat);
            Name = "frmDoiMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi mật khẩu";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Load += frmDoiMatKhau_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
