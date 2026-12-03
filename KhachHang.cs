using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class KhachHang
    {
        ThaotacCSDL db;

        public KhachHang()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("KhachHang", "MaKH", "KH", 3);
        }

        public DataTable getDSKhachHang(string tuKhoa = "")
        {
            string sql = @"SELECT MaKH, TenKH, SoDienThoaiKH, EmailKH, DiaChiKH FROM KhachHang
                          WHERE (MaKH LIKE @kw OR TenKH LIKE @kw OR SoDienThoaiKH LIKE @kw)
                          ORDER BY MaKH";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addKhachHang(string maKH, string tenKH, string soDienThoaiKH, string emailKH, string diaChiKH)
        {
            string sql = "INSERT INTO KhachHang (MaKH, TenKH, SoDienThoaiKH, EmailKH, DiaChiKH) VALUES (@MaKH, @TenKH, @SoDienThoaiKH, @EmailKH, @DiaChiKH)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaKH", maKH),
                ThaotacCSDL.P("@TenKH", tenKH),
                ThaotacCSDL.P("@SoDienThoaiKH", soDienThoaiKH),
                ThaotacCSDL.P("@EmailKH", string.IsNullOrWhiteSpace(emailKH) ? null : emailKH),
                ThaotacCSDL.P("@DiaChiKH", diaChiKH));
        }

        public void updateKhachHang(string maKH, string tenKH, string soDienThoaiKH, string emailKH, string diaChiKH)
        {
            string sql = "UPDATE KhachHang SET TenKH = @TenKH, SoDienThoaiKH = @SoDienThoaiKH, EmailKH = @EmailKH, DiaChiKH = @DiaChiKH WHERE MaKH = @MaKH";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaKH", maKH),
                ThaotacCSDL.P("@TenKH", tenKH),
                ThaotacCSDL.P("@SoDienThoaiKH", soDienThoaiKH),
                ThaotacCSDL.P("@EmailKH", string.IsNullOrWhiteSpace(emailKH) ? null : emailKH),
                ThaotacCSDL.P("@DiaChiKH", diaChiKH));
        }

        public void deleteKhachHang(string maKH)
        {
            string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaKH", maKH));
        }
    }
}
