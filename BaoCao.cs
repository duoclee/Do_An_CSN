using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class BaoCao
    {
        ThaotacCSDL db;

        public BaoCao()
        {
            db = new ThaotacCSDL();
        }

        public DataTable getBaoCaoTheoQuy(int? nam = null)
        {
            if (nam.HasValue)
            {
                return db.Execute("SELECT Nam, Quy, SoDonHang, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoQuy WHERE Nam = @nam ORDER BY Quy",
                    ThaotacCSDL.P("@nam", nam.Value));
            }
            return db.Execute("SELECT Nam, Quy, SoDonHang, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoQuy ORDER BY Nam DESC, Quy");
        }

        public DataTable getBaoCaoTheoNam()
        {
            return db.Execute("SELECT Nam, SoDonHang, TongSoLuongBan, TongDoanhThu FROM vw_BaoCaoTheoNam ORDER BY Nam DESC");
        }
    }
}
