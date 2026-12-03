using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class NhomSanPham
    {
        ThaotacCSDL db;

        public NhomSanPham()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("NhomSanPham", "MaNhom", "NSP", 3);
        }

        public DataTable getDSNhomSanPham(string tuKhoa = "")
        {
            string sql = @"SELECT MaNhom, TenNhom, MoTa FROM NhomSanPham
                          WHERE (MaNhom LIKE @kw OR TenNhom LIKE @kw)
                          ORDER BY MaNhom";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addNhomSanPham(string maNhom, string tenNhom, string moTa)
        {
            string sql = "INSERT INTO NhomSanPham (MaNhom, TenNhom, MoTa) VALUES (@MaNhom, @TenNhom, @MoTa)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNhom", maNhom),
                ThaotacCSDL.P("@TenNhom", tenNhom),
                ThaotacCSDL.P("@MoTa", string.IsNullOrWhiteSpace(moTa) ? null : moTa));
        }

        public void updateNhomSanPham(string maNhom, string tenNhom, string moTa)
        {
            string sql = "UPDATE NhomSanPham SET TenNhom = @TenNhom, MoTa = @MoTa WHERE MaNhom = @MaNhom";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaNhom", maNhom),
                ThaotacCSDL.P("@TenNhom", tenNhom),
                ThaotacCSDL.P("@MoTa", string.IsNullOrWhiteSpace(moTa) ? null : moTa));
        }

        public void deleteNhomSanPham(string maNhom)
        {
            string sql = "DELETE FROM NhomSanPham WHERE MaNhom = @MaNhom";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaNhom", maNhom));
        }
    }
}
