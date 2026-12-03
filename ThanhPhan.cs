using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class ThanhPhan
    {
        ThaotacCSDL db;

        public ThanhPhan()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("ThanhPhan", "MaTP", "TP", 3);
        }

        public DataTable getDSThanhPhan(string tuKhoa = "")
        {
            string sql = @"SELECT MaTP, TenThanhPhan, MoTaTP FROM ThanhPhan
                          WHERE (MaTP LIKE @kw OR TenThanhPhan LIKE @kw)
                          ORDER BY MaTP";
            return db.Execute(sql, ThaotacCSDL.P("@kw", "%" + tuKhoa + "%"));
        }

        public void addThanhPhan(string maTP, string tenThanhPhan, string moTaTP)
        {
            string sql = "INSERT INTO ThanhPhan (MaTP, TenThanhPhan, MoTaTP) VALUES (@MaTP, @TenThanhPhan, @MoTaTP)";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaTP", maTP),
                ThaotacCSDL.P("@TenThanhPhan", tenThanhPhan),
                ThaotacCSDL.P("@MoTaTP", string.IsNullOrWhiteSpace(moTaTP) ? null : moTaTP));
        }

        public void updateThanhPhan(string maTP, string tenThanhPhan, string moTaTP)
        {
            string sql = "UPDATE ThanhPhan SET TenThanhPhan = @TenThanhPhan, MoTaTP = @MoTaTP WHERE MaTP = @MaTP";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@MaTP", maTP),
                ThaotacCSDL.P("@TenThanhPhan", tenThanhPhan),
                ThaotacCSDL.P("@MoTaTP", string.IsNullOrWhiteSpace(moTaTP) ? null : moTaTP));
        }

        public void deleteThanhPhan(string maTP)
        {
            string sql = "DELETE FROM ThanhPhan WHERE MaTP = @MaTP";
            db.ExecuteNonQuery(sql, ThaotacCSDL.P("@MaTP", maTP));
        }
    }
}
