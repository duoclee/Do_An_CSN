using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmDatHang : Form
    {
        DonHang dh = new DonHang();
        KhachHang kh = new KhachHang();
        NhanVien nv = new NhanVien();
        SanPham sp = new SanPham();
        DataTable dtKH;
        DataTable dtSanPham;
        DataTable dtGioHang = new DataTable();

        public frmDatHang()
        {
            InitializeComponent();
            dtGioHang.Columns.Add("MaSP", typeof(string));
            dtGioHang.Columns.Add("TenSP", typeof(string));
            dtGioHang.Columns.Add("DonViTinh", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("SLSanPham", typeof(int));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
        }

        private void LoadCombos()
        {
            dtKH = kh.getDSKhachHang();
            cb_KhachHang.DataSource = dtKH;
            cb_KhachHang.ValueMember = "MaKH";
            cb_KhachHang.DisplayMember = "TenKH";

            cb_NhanVien.DataSource = nv.getDSNhanVien();
            cb_NhanVien.ValueMember = "MaNV";
            cb_NhanVien.DisplayMember = "HoTenNV";
            if (UserSession.DaDangNhap)
                cb_NhanVien.SelectedValue = UserSession.MaNV;

            dtSanPham = sp.getDSSanPham();
            cb_SanPham.DataSource = dtSanPham;
            cb_SanPham.ValueMember = "MaSP";
            cb_SanPham.DisplayMember = "TenSP";
        }

        private void frmDatHang_Load(object sender, EventArgs e)
        {
            LoadCombos();
            gridView.DataSource = dtGioHang;
            gridView.Columns["MaSP"].HeaderText = "Mã SP";
            gridView.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            gridView.Columns["DonViTinh"].HeaderText = "ĐVT";
            gridView.Columns["DonGia"].HeaderText = "Đơn giá";
            gridView.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            gridView.Columns["SLSanPham"].HeaderText = "Số lượng";
            gridView.Columns["ThanhTien"].HeaderText = "Thành tiền";
            gridView.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            cb_NhanVien.Enabled = TienIch.LaQuanLy;
            btnLamMoi_Click(sender, e);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDH.Text = dh.taoMaMoi();
            dtpNgayLap.Value = DateTime.Now;
            if (cb_HinhThuc.Items.Count > 0) cb_HinhThuc.SelectedIndex = 0;
            if (cb_TTThanhToan.Items.Count > 0) cb_TTThanhToan.SelectedIndex = 0;
            if (cb_TTGiaoHang.Items.Count > 0) cb_TTGiaoHang.SelectedIndex = 0;
            chkNgayGiao.Checked = false;
            dtpNgayGiao.Value = DateTime.Today;
            txtGiamGia.Text = "0";
            txtSoLuong.Text = "1";
            dtGioHang.Rows.Clear();
            if (cb_KhachHang.Items.Count > 0) cb_KhachHang.SelectedIndex = 0;
            cb_KhachHang_SelectedIndexChanged(sender, e);
            CapNhatTongTien();
        }

        private void cb_KhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dtKH == null) return;
            if (cb_KhachHang.SelectedValue is string ma)
            {
                DataRow[] found = dtKH.Select("MaKH = '" + ma.Replace("'", "''") + "'");
                if (found.Length > 0)
                    txtDiaChiGiao.Text = found[0]["DiaChiKH"].ToString();
            }
        }

        private void chkNgayGiao_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayGiao.Enabled = chkNgayGiao.Checked;
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private decimal LayGiamGia()
        {
            if (!decimal.TryParse(txtGiamGia.Text.Trim(), out decimal gg) || gg < 0 || gg > 100)
                return 0;
            return gg;
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in dtGioHang.Rows)
                tong += Convert.ToDecimal(row["ThanhTien"]);
            decimal gg = LayGiamGia();
            decimal thanhToan = Math.Round(tong * (1 - gg / 100m), 0);
            lblTongTien.Text = "Tạm tính: " + tong.ToString("N0") + " VNĐ   |   Giảm " + gg + "%   |   Thành tiền: " + thanhToan.ToString("N0") + " VNĐ";
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            try
            {
                if (cb_SanPham.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!");
                    return;
                }
                string maSP = cb_SanPham.SelectedValue.ToString();
                if (!int.TryParse(txtSoLuong.Text.Trim(), out int slBan) || slBan <= 0)
                {
                    MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!");
                    return;
                }

                DataRow[] found = dtSanPham.Select("MaSP = '" + maSP.Replace("'", "''") + "'");
                if (found.Length == 0) return;

                int tonKho = Convert.ToInt32(found[0]["SoLuongTon"]);
                decimal donGia = Convert.ToDecimal(found[0]["DonGia"]);
                string tenSP = found[0]["TenSP"].ToString();
                string dvt = found[0]["DonViTinh"].ToString();
                DateTime hsd = Convert.ToDateTime(found[0]["HanSuDung"]);

                if (hsd.Date < DateTime.Today)
                {
                    MessageBox.Show("Sản phẩm đã hết hạn sử dụng (" + hsd.ToString("dd/MM/yyyy") + "), không thể bán!");
                    return;
                }

                DataRow existingRow = null;
                foreach (DataRow row in dtGioHang.Rows)
                {
                    if (row["MaSP"].ToString() == maSP)
                    {
                        existingRow = row;
                        break;
                    }
                }

                int slHienTai = existingRow == null ? 0 : Convert.ToInt32(existingRow["SLSanPham"]);
                int tongSL = slHienTai + slBan;
                if (tongSL > tonKho)
                {
                    MessageBox.Show("Không đủ tồn kho! Hiện còn: " + tonKho + " (trong đơn đã có: " + slHienTai + ")");
                    return;
                }

                if (existingRow != null)
                {
                    existingRow["SLSanPham"] = tongSL;
                    existingRow["ThanhTien"] = donGia * tongSL;
                }
                else
                {
                    dtGioHang.Rows.Add(maSP, tenSP, dvt, donGia, slBan, donGia * slBan);
                }
                CapNhatTongTien();
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (gridView.CurrentRow != null && gridView.CurrentRow.Index >= 0 && gridView.CurrentRow.Index < dtGioHang.Rows.Count)
            {
                dtGioHang.Rows.RemoveAt(gridView.CurrentRow.Index);
                CapNhatTongTien();
            }
        }

        private void btnTaoDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtGioHang.Rows.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm ít nhất 1 sản phẩm vào đơn hàng!");
                    return;
                }
                if (cb_KhachHang.SelectedValue == null || cb_NhanVien.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng và nhân viên lập đơn!");
                    return;
                }
                if (txtDiaChiGiao.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập địa chỉ giao hàng!");
                    return;
                }
                if (!decimal.TryParse(txtGiamGia.Text.Trim(), out decimal giamGia) || giamGia < 0 || giamGia > 100)
                {
                    MessageBox.Show("Giảm giá phải là số từ 0 đến 100 (%)!");
                    return;
                }

                DateTime? ngayGiao = null;
                if (chkNgayGiao.Checked)
                {
                    if (dtpNgayGiao.Value.Date < dtpNgayLap.Value.Date)
                    {
                        MessageBox.Show("Ngày giao không được trước ngày lập đơn!");
                        return;
                    }
                    ngayGiao = dtpNgayGiao.Value.Date;
                }

                string maDH = txtMaDH.Text.Trim();
                dh.taoDonHang(maDH, dtpNgayLap.Value, giamGia, cb_HinhThuc.Text, cb_TTThanhToan.Text, cb_TTGiaoHang.Text,
                    txtDiaChiGiao.Text.Trim(), ngayGiao,
                    cb_KhachHang.SelectedValue.ToString(), cb_NhanVien.SelectedValue.ToString(), dtGioHang);

                MessageBox.Show("Đã tạo đơn hàng " + maDH + " thành công!");
                LoadCombos();
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnCapNhatKH_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.ShowDialog();
            LoadCombos();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
