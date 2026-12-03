using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class SanPham
    {
        ThaotacCSDL db;

        public SanPham()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("SanPham", "MaSP", "SP", 3);
        }

        public DataTable getDSSanPham(string tuKhoa = "")
        {
            string sql = @"SELECT sp.MaSP, sp.TenSP, sp.DonViTinh, sp.QuyCach, sp.DonGia, sp.SoLuongTon, sp.NgaySanXuat, sp.HanSuDung, sp.MoTaSP, sp.MaNhom, n.TenNhom, sp.MaNSX, x.TenNSX FROM SanPham sp INNER JOIN NhomSanPham n ON sp.MaNhom = n.MaNhom INNER JOIN NhaSanXuat x ON sp.MaNSX = x.MaNSX
                          WHERE (sp.MaSP LIKE @kw OR sp.TenSP LIKE @kw OR n.TenNhom LIKE @kw OR x.TenNSX LIKE @kw)
                          ORDER BY sp.MaSP";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addSanPham(string maSP, string tenSP, string donViTinh, string quyCach, decimal donGia, int soLuongTon, DateTime ngaySanXuat, DateTime hanSuDung, string maNhom, string maNSX, string moTaSP)
        {
            string sql = "INSERT INTO SanPham (MaSP, TenSP, DonViTinh, QuyCach, DonGia, SoLuongTon, NgaySanXuat, HanSuDung, MaNhom, MaNSX, MoTaSP) VALUES (@MaSP, @TenSP, @DonViTinh, @QuyCach, @DonGia, @SoLuongTon, @NgaySanXuat, @HanSuDung, @MaNhom, @MaNSX, @MoTaSP)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaSP", maSP),
                ThaotacCSDL.P("@TenSP", tenSP),
                ThaotacCSDL.P("@DonViTinh", donViTinh),
                ThaotacCSDL.P("@QuyCach", quyCach),
                ThaotacCSDL.P("@DonGia", donGia),
                ThaotacCSDL.P("@SoLuongTon", soLuongTon),
                ThaotacCSDL.P("@NgaySanXuat", ngaySanXuat),
                ThaotacCSDL.P("@HanSuDung", hanSuDung),
                ThaotacCSDL.P("@MaNhom", maNhom),
                ThaotacCSDL.P("@MaNSX", maNSX),
                ThaotacCSDL.P("@MoTaSP", string.IsNullOrWhiteSpace(moTaSP) ? null : moTaSP));
        }

        public void updateSanPham(string maSP, string tenSP, string donViTinh, string quyCach, decimal donGia, int soLuongTon, DateTime ngaySanXuat, DateTime hanSuDung, string maNhom, string maNSX, string moTaSP)
        {
            string sql = "UPDATE SanPham SET TenSP = @TenSP, DonViTinh = @DonViTinh, QuyCach = @QuyCach, DonGia = @DonGia, SoLuongTon = @SoLuongTon, NgaySanXuat = @NgaySanXuat, HanSuDung = @HanSuDung, MaNhom = @MaNhom, MaNSX = @MaNSX, MoTaSP = @MoTaSP WHERE MaSP = @MaSP";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaSP", maSP),
                ThaotacCSDL.P("@TenSP", tenSP),
                ThaotacCSDL.P("@DonViTinh", donViTinh),
                ThaotacCSDL.P("@QuyCach", quyCach),
                ThaotacCSDL.P("@DonGia", donGia),
                ThaotacCSDL.P("@SoLuongTon", soLuongTon),
                ThaotacCSDL.P("@NgaySanXuat", ngaySanXuat),
                ThaotacCSDL.P("@HanSuDung", hanSuDung),
                ThaotacCSDL.P("@MaNhom", maNhom),
                ThaotacCSDL.P("@MaNSX", maNSX),
                ThaotacCSDL.P("@MoTaSP", string.IsNullOrWhiteSpace(moTaSP) ? null : moTaSP));
        }

        public void deleteSanPham(string maSP)
        {
            string sql = "DELETE FROM SanPham WHERE MaSP = @MaSP";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaSP", maSP));
        }

        public void nhapSoLuong(string maSP, int soLuongNhap)
        {
            string sql = "UPDATE SanPham SET SoLuongTon = SoLuongTon + @sl WHERE MaSP = @ma";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@sl", soLuongNhap), ThaotacCSDL.P("@ma", maSP));
        }

        // ---------- Thanh phan cua san pham (quan he Chua - TLTP) ----------
        public DataTable getThanhPhanCuaSP(string maSP)
        {
            string sql = @"SELECT tp.MaTP, tp.TenThanhPhan, st.TLTP
                           FROM SanPham_ThanhPhan st INNER JOIN ThanhPhan tp ON st.MaTP = tp.MaTP
                           WHERE st.MaSP = @ma ORDER BY tp.MaTP";
            return db.Execute(sql, ThaotacCSDL.P("@ma", maSP));
        }

        public void luuThanhPhanSP(string maSP, string maTP, decimal tltp)
        {
            string sql = @"IF EXISTS (SELECT 1 FROM SanPham_ThanhPhan WHERE MaSP = @ma AND MaTP = @tp)
                               UPDATE SanPham_ThanhPhan SET TLTP = @tl WHERE MaSP = @ma AND MaTP = @tp
                           ELSE
                               INSERT INTO SanPham_ThanhPhan (MaSP, MaTP, TLTP) VALUES (@ma, @tp, @tl)";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@ma", maSP), ThaotacCSDL.P("@tp", maTP), ThaotacCSDL.P("@tl", tltp));
        }

        public void xoaThanhPhanSP(string maSP, string maTP)
        {
            db.ExecuteNonQuery("DELETE FROM SanPham_ThanhPhan WHERE MaSP = @ma AND MaTP = @tp",
                ThaotacCSDL.P("@ma", maSP), ThaotacCSDL.P("@tp", maTP));
        }

        // ---------- Cay trong cua san pham (quan he Cho - SLCT) ----------
        public DataTable getCayTrongCuaSP(string maSP)
        {
            string sql = @"SELECT ct.MaCT, ct.TenCayTrong, ct.LoaiCayTrong, sc.SLCT
                           FROM SanPham_CayTrong sc INNER JOIN CayTrong ct ON sc.MaCT = ct.MaCT
                           WHERE sc.MaSP = @ma ORDER BY ct.MaCT";
            return db.Execute(sql, ThaotacCSDL.P("@ma", maSP));
        }

        public void luuCayTrongSP(string maSP, string maCT, int slct)
        {
            string sql = @"IF EXISTS (SELECT 1 FROM SanPham_CayTrong WHERE MaSP = @ma AND MaCT = @ct)
                               UPDATE SanPham_CayTrong SET SLCT = @sl WHERE MaSP = @ma AND MaCT = @ct
                           ELSE
                               INSERT INTO SanPham_CayTrong (MaSP, MaCT, SLCT) VALUES (@ma, @ct, @sl)";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@ma", maSP), ThaotacCSDL.P("@ct", maCT), ThaotacCSDL.P("@sl", slct));
        }

        public void xoaCayTrongSP(string maSP, string maCT)
        {
            db.ExecuteNonQuery("DELETE FROM SanPham_CayTrong WHERE MaSP = @ma AND MaCT = @ct",
                ThaotacCSDL.P("@ma", maSP), ThaotacCSDL.P("@ct", maCT));
        }
    }
}
