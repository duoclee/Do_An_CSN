using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class NhaSanXuat
    {
        ThaotacCSDL db;

        public NhaSanXuat()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("NhaSanXuat", "MaNSX", "NSX", 3);
        }

        public DataTable getDSNhaSanXuat(string tuKhoa = "")
        {
            string sql = @"SELECT MaNSX, TenNSX, QuocGia, DiaChiNSX, SoDienThoaiNSX, EmailNSX FROM NhaSanXuat
                          WHERE (MaNSX LIKE @kw OR TenNSX LIKE @kw OR QuocGia LIKE @kw)
                          ORDER BY MaNSX";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addNhaSanXuat(string maNSX, string tenNSX, string quocGia, string diaChiNSX, string soDienThoaiNSX, string emailNSX)
        {
            string sql = "INSERT INTO NhaSanXuat (MaNSX, TenNSX, QuocGia, DiaChiNSX, SoDienThoaiNSX, EmailNSX) VALUES (@MaNSX, @TenNSX, @QuocGia, @DiaChiNSX, @SoDienThoaiNSX, @EmailNSX)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNSX", maNSX),
                ThaotacCSDL.P("@TenNSX", tenNSX),
                ThaotacCSDL.P("@QuocGia", quocGia),
                ThaotacCSDL.P("@DiaChiNSX", diaChiNSX),
                ThaotacCSDL.P("@SoDienThoaiNSX", soDienThoaiNSX),
                ThaotacCSDL.P("@EmailNSX", string.IsNullOrWhiteSpace(emailNSX) ? null : emailNSX));
        }

        public void updateNhaSanXuat(string maNSX, string tenNSX, string quocGia, string diaChiNSX, string soDienThoaiNSX, string emailNSX)
        {
            string sql = "UPDATE NhaSanXuat SET TenNSX = @TenNSX, QuocGia = @QuocGia, DiaChiNSX = @DiaChiNSX, SoDienThoaiNSX = @SoDienThoaiNSX, EmailNSX = @EmailNSX WHERE MaNSX = @MaNSX";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNSX", maNSX),
                ThaotacCSDL.P("@TenNSX", tenNSX),
                ThaotacCSDL.P("@QuocGia", quocGia),
                ThaotacCSDL.P("@DiaChiNSX", diaChiNSX),
                ThaotacCSDL.P("@SoDienThoaiNSX", soDienThoaiNSX),
                ThaotacCSDL.P("@EmailNSX", string.IsNullOrWhiteSpace(emailNSX) ? null : emailNSX));
        }

        public void deleteNhaSanXuat(string maNSX)
        {
            string sql = "DELETE FROM NhaSanXuat WHERE MaNSX = @MaNSX";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaNSX", maNSX));
        }
    }
}
