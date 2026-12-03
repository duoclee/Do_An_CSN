using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class NhanVien
    {
        ThaotacCSDL db;

        public NhanVien()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("NhanVien", "MaNV", "NV", 3);
        }

        public DataTable getDSNhanVien(string tuKhoa = "")
        {
            string sql = @"SELECT MaNV, HoTenNV, GioiTinhNV, NgaySinhNV, SoDienThoaiNV, ChucVuNV, TenDangNhapNV FROM NhanVien
                          WHERE (MaNV LIKE @kw OR HoTenNV LIKE @kw OR SoDienThoaiNV LIKE @kw OR TenDangNhapNV LIKE @kw)
                          ORDER BY MaNV";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addNhanVien(string maNV, string hoTenNV, string gioiTinhNV, DateTime ngaySinhNV, string soDienThoaiNV, string chucVuNV, string tenDangNhapNV, string matKhauNV)
        {
            string sql = "INSERT INTO NhanVien (MaNV, HoTenNV, GioiTinhNV, NgaySinhNV, SoDienThoaiNV, ChucVuNV, TenDangNhapNV, MatKhauNV) VALUES (@MaNV, @HoTenNV, @GioiTinhNV, @NgaySinhNV, @SoDienThoaiNV, @ChucVuNV, @TenDangNhapNV, @MatKhauNV)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNV", maNV),
                ThaotacCSDL.P("@HoTenNV", hoTenNV),
                ThaotacCSDL.P("@GioiTinhNV", gioiTinhNV),
                ThaotacCSDL.P("@NgaySinhNV", ngaySinhNV),
                ThaotacCSDL.P("@SoDienThoaiNV", soDienThoaiNV),
                ThaotacCSDL.P("@ChucVuNV", chucVuNV),
                ThaotacCSDL.P("@TenDangNhapNV", tenDangNhapNV),
                ThaotacCSDL.P("@MatKhauNV", string.IsNullOrEmpty(matKhauNV) ? null : matKhauNV));
        }

        public void updateNhanVien(string maNV, string hoTenNV, string gioiTinhNV, DateTime ngaySinhNV, string soDienThoaiNV, string chucVuNV, string tenDangNhapNV, string matKhauNV)
        {
            string sql = "UPDATE NhanVien SET HoTenNV = @HoTenNV, GioiTinhNV = @GioiTinhNV, NgaySinhNV = @NgaySinhNV, SoDienThoaiNV = @SoDienThoaiNV, ChucVuNV = @ChucVuNV, TenDangNhapNV = @TenDangNhapNV, MatKhauNV = CASE WHEN @MatKhauNV IS NULL THEN MatKhauNV ELSE @MatKhauNV END WHERE MaNV = @MaNV";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNV", maNV),
                ThaotacCSDL.P("@HoTenNV", hoTenNV),
                ThaotacCSDL.P("@GioiTinhNV", gioiTinhNV),
                ThaotacCSDL.P("@NgaySinhNV", ngaySinhNV),
                ThaotacCSDL.P("@SoDienThoaiNV", soDienThoaiNV),
                ThaotacCSDL.P("@ChucVuNV", chucVuNV),
                ThaotacCSDL.P("@TenDangNhapNV", tenDangNhapNV),
                ThaotacCSDL.P("@MatKhauNV", string.IsNullOrEmpty(matKhauNV) ? null : matKhauNV));
        }

        public void deleteNhanVien(string maNV)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaNV", maNV));
        }

        public DataTable dangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT MaNV, HoTenNV, ChucVuNV, TenDangNhapNV
                           FROM NhanVien
                           WHERE TenDangNhapNV = @u AND MatKhauNV = @p";
            return db.Execute(sql, ThaotacCSDL.P("@u", tenDangNhap), ThaotacCSDL.P("@p", matKhau));
        }

        public void doiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string sql = "UPDATE NhanVien SET MatKhauNV = @p WHERE TenDangNhapNV = @u";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@u", tenDangNhap), ThaotacCSDL.P("@p", matKhauMoi));
        }
    }
}
