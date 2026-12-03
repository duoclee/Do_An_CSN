using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class ThaotacCSDL
    {
        // Doi chuoi ket noi cho phu hop may cua ban (ten server, ten CSDL)
        public static readonly string ChuoiKetNoi =
            @"Data Source=.\SQLEXPRESS; Database=QLCuaHangVatTuNongNghiep; Integrated Security=True; TrustServerCertificate=True;";

        // Tao tham so (null -> DBNull)
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        // Cho cau lenh SELECT
        public DataTable Execute(string sqlStr, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlDataAdapter da = new SqlDataAdapter(sqlStr, conn))
            {
                if (ps != null && ps.Length > 0) da.SelectCommand.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Cho cau lenh Them, Xoa, Sua
        public void ExecuteNonQuery(string sqlStr, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sqlStr, conn))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Tao ma tu dong tang theo tien to (VD: KH001 -> KH002)
        public string TaoMaTuDong(string tenBang, string tenCotMa, string tienTo, int doDaiSo = 3)
        {
            string sql = string.Format("SELECT {0} FROM {1} WHERE {0} LIKE @tt", tenCotMa, tenBang);
            DataTable dt = Execute(sql, P("@tt", tienTo + "%"));

            int max = 0;
            foreach (DataRow row in dt.Rows)
            {
                string ma = row[0].ToString().Trim();
                if (ma.Length > tienTo.Length)
                {
                    string phanSo = ma.Substring(tienTo.Length);
                    if (int.TryParse(phanSo, out int so) && so > max)
                        max = so;
                }
            }
            return tienTo + (max + 1).ToString("D" + doDaiSo);
        }
    }
}
