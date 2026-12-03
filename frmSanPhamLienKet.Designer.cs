namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmSanPhamLienKet
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSec1;
        private DataGridView gridThanhPhan;
        private Label lblTP;
        private ComboBox cbThanhPhan;
        private Label lblTLTP;
        private TextBox txtTLTP;
        private Button btnLuuTP;
        private Button btnXoaTP;
        private Label lblSec2;
        private DataGridView gridCayTrong;
        private Label lblCT;
        private ComboBox cbCayTrong;
        private Label lblSLCT;
        private TextBox txtSLCT;
        private Button btnLuuCT;
        private Button btnXoaCT;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSec1 = new Label();
            gridThanhPhan = new DataGridView();
            lblTP = new Label();
            cbThanhPhan = new ComboBox();
            lblTLTP = new Label();
            txtTLTP = new TextBox();
            btnLuuTP = new Button();
            btnXoaTP = new Button();
            lblSec2 = new Label();
            gridCayTrong = new DataGridView();
            lblCT = new Label();
            cbCayTrong = new ComboBox();
            lblSLCT = new Label();
            txtSLCT = new TextBox();
            btnLuuCT = new Button();
            btnXoaCT = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridThanhPhan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCayTrong).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(860, 40);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.UseMnemonic = false;
            lblTitle.TabIndex = 0;
            // 
            // lblSec1
            // 
            lblSec1.AutoSize = true;
            lblSec1.Location = new Point(30, 62);
            lblSec1.Name = "lblSec1";
            lblSec1.Text = "THÀNH PHẦN / HOẠT CHẤT CỦA SẢN PHẨM (tỷ lệ - %)";
            lblSec1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec1.TabIndex = 1;
            // 
            // gridThanhPhan
            // 
            gridThanhPhan.Size = new Size(800, 150);
            gridThanhPhan.Location = new Point(30, 92);
            gridThanhPhan.Name = "gridThanhPhan";
            gridThanhPhan.AllowUserToAddRows = false;
            gridThanhPhan.AllowUserToDeleteRows = false;
            gridThanhPhan.ReadOnly = true;
            gridThanhPhan.MultiSelect = false;
            gridThanhPhan.RowHeadersVisible = false;
            gridThanhPhan.BackgroundColor = Color.White;
            gridThanhPhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridThanhPhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridThanhPhan.TabIndex = 2;
            gridThanhPhan.CellClick += gridThanhPhan_CellClick;
            // 
            // lblTP
            // 
            lblTP.AutoSize = true;
            lblTP.Location = new Point(30, 257);
            lblTP.Name = "lblTP";
            lblTP.Text = "Thành phần";
            lblTP.TabIndex = 3;
            // 
            // cbThanhPhan
            // 
            cbThanhPhan.Size = new Size(250, 25);
            cbThanhPhan.Location = new Point(125, 254);
            cbThanhPhan.Name = "cbThanhPhan";
            cbThanhPhan.DropDownStyle = ComboBoxStyle.DropDownList;
            cbThanhPhan.FormattingEnabled = true;
            cbThanhPhan.TabIndex = 4;
            // 
            // lblTLTP
            // 
            lblTLTP.AutoSize = true;
            lblTLTP.Location = new Point(395, 257);
            lblTLTP.Name = "lblTLTP";
            lblTLTP.Text = "Tỷ lệ (%)";
            lblTLTP.TabIndex = 5;
            // 
            // txtTLTP
            // 
            txtTLTP.Size = new Size(80, 25);
            txtTLTP.Location = new Point(475, 254);
            txtTLTP.Name = "txtTLTP";
            txtTLTP.TabIndex = 6;
            // 
            // btnLuuTP
            // 
            btnLuuTP.Size = new Size(150, 32);
            btnLuuTP.Location = new Point(575, 251);
            btnLuuTP.Name = "btnLuuTP";
            btnLuuTP.Text = "Thêm / Cập nhật";
            btnLuuTP.UseVisualStyleBackColor = true;
            btnLuuTP.TabIndex = 7;
            btnLuuTP.Click += btnLuuTP_Click;
            // 
            // btnXoaTP
            // 
            btnXoaTP.Size = new Size(95, 32);
            btnXoaTP.Location = new Point(735, 251);
            btnXoaTP.Name = "btnXoaTP";
            btnXoaTP.Text = "Xóa";
            btnXoaTP.UseVisualStyleBackColor = true;
            btnXoaTP.TabIndex = 8;
            btnXoaTP.Click += btnXoaTP_Click;
            // 
            // lblSec2
            // 
            lblSec2.AutoSize = true;
            lblSec2.Location = new Point(30, 312);
            lblSec2.Name = "lblSec2";
            lblSec2.Text = "CÂY TRỒNG SỬ DỤNG SẢN PHẨM (SLCT: lượng dùng cho 1 ha)";
            lblSec2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec2.TabIndex = 9;
            // 
            // gridCayTrong
            // 
            gridCayTrong.Size = new Size(800, 150);
            gridCayTrong.Location = new Point(30, 342);
            gridCayTrong.Name = "gridCayTrong";
            gridCayTrong.AllowUserToAddRows = false;
            gridCayTrong.AllowUserToDeleteRows = false;
            gridCayTrong.ReadOnly = true;
            gridCayTrong.MultiSelect = false;
            gridCayTrong.RowHeadersVisible = false;
            gridCayTrong.BackgroundColor = Color.White;
            gridCayTrong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCayTrong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCayTrong.TabIndex = 10;
            gridCayTrong.CellClick += gridCayTrong_CellClick;
            // 
            // lblCT
            // 
            lblCT.AutoSize = true;
            lblCT.Location = new Point(30, 507);
            lblCT.Name = "lblCT";
            lblCT.Text = "Cây trồng";
            lblCT.TabIndex = 11;
            // 
            // cbCayTrong
            // 
            cbCayTrong.Size = new Size(250, 25);
            cbCayTrong.Location = new Point(125, 504);
            cbCayTrong.Name = "cbCayTrong";
            cbCayTrong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCayTrong.FormattingEnabled = true;
            cbCayTrong.TabIndex = 12;
            // 
            // lblSLCT
            // 
            lblSLCT.AutoSize = true;
            lblSLCT.Location = new Point(395, 507);
            lblSLCT.Name = "lblSLCT";
            lblSLCT.Text = "Lượng dùng/ha";
            lblSLCT.TabIndex = 13;
            // 
            // txtSLCT
            // 
            txtSLCT.Size = new Size(80, 25);
            txtSLCT.Location = new Point(475, 504);
            txtSLCT.Name = "txtSLCT";
            txtSLCT.TabIndex = 14;
            // 
            // btnLuuCT
            // 
            btnLuuCT.Size = new Size(150, 32);
            btnLuuCT.Location = new Point(575, 501);
            btnLuuCT.Name = "btnLuuCT";
            btnLuuCT.Text = "Thêm / Cập nhật";
            btnLuuCT.UseVisualStyleBackColor = true;
            btnLuuCT.TabIndex = 15;
            btnLuuCT.Click += btnLuuCT_Click;
            // 
            // btnXoaCT
            // 
            btnXoaCT.Size = new Size(95, 32);
            btnXoaCT.Location = new Point(735, 501);
            btnXoaCT.Name = "btnXoaCT";
            btnXoaCT.Text = "Xóa";
            btnXoaCT.UseVisualStyleBackColor = true;
            btnXoaCT.TabIndex = 16;
            btnXoaCT.Click += btnXoaCT_Click;
            // 
            // btnThoat
            // 
            btnThoat.Size = new Size(95, 34);
            btnThoat.Location = new Point(735, 555);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Đóng";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.TabIndex = 17;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmSanPhamLienKet
            // 
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(860, 610);
            Controls.Add(lblTitle);
            Controls.Add(lblSec1);
            Controls.Add(gridThanhPhan);
            Controls.Add(lblTP);
            Controls.Add(cbThanhPhan);
            Controls.Add(lblTLTP);
            Controls.Add(txtTLTP);
            Controls.Add(btnLuuTP);
            Controls.Add(btnXoaTP);
            Controls.Add(lblSec2);
            Controls.Add(gridCayTrong);
            Controls.Add(lblCT);
            Controls.Add(cbCayTrong);
            Controls.Add(lblSLCT);
            Controls.Add(txtSLCT);
            Controls.Add(btnLuuCT);
            Controls.Add(btnXoaCT);
            Controls.Add(btnThoat);
            Name = "frmSanPhamLienKet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thành phần và cây trồng của sản phẩm";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Load += frmSanPhamLienKet_Load;
            ((System.ComponentModel.ISupportInitialize)gridThanhPhan).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridCayTrong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
