using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class CayTrong
    {
        ThaotacCSDL db;

        public CayTrong()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("CayTrong", "MaCT", "CT", 3);
        }

        public DataTable getDSCayTrong(string tuKhoa = "")
        {
            string sql = @"SELECT MaCT, TenCayTrong, LoaiCayTrong, MoTaCT FROM CayTrong
                          WHERE (MaCT LIKE @kw OR TenCayTrong LIKE @kw OR LoaiCayTrong LIKE @kw)
                          ORDER BY MaCT";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addCayTrong(string maCT, string tenCayTrong, string loaiCayTrong, string moTaCT)
        {
            string sql = "INSERT INTO CayTrong (MaCT, TenCayTrong, LoaiCayTrong, MoTaCT) VALUES (@MaCT, @TenCayTrong, @LoaiCayTrong, @MoTaCT)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaCT", maCT),
                ThaotacCSDL.P("@TenCayTrong", tenCayTrong),
                ThaotacCSDL.P("@LoaiCayTrong", loaiCayTrong),
                ThaotacCSDL.P("@MoTaCT", string.IsNullOrWhiteSpace(moTaCT) ? null : moTaCT));
        }

        public void updateCayTrong(string maCT, string tenCayTrong, string loaiCayTrong, string moTaCT)
        {
            string sql = "UPDATE CayTrong SET TenCayTrong = @TenCayTrong, LoaiCayTrong = @LoaiCayTrong, MoTaCT = @MoTaCT WHERE MaCT = @MaCT";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaCT", maCT),
                ThaotacCSDL.P("@TenCayTrong", tenCayTrong),
                ThaotacCSDL.P("@LoaiCayTrong", loaiCayTrong),
                ThaotacCSDL.P("@MoTaCT", string.IsNullOrWhiteSpace(moTaCT) ? null : moTaCT));
        }

        public void deleteCayTrong(string maCT)
        {
            string sql = "DELETE FROM CayTrong WHERE MaCT = @MaCT";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaCT", maCT));
        }
    }
}
