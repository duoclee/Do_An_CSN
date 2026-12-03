using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public class DonHang
    {
        ThaotacCSDL db;

        public DonHang()
        {
            db = new ThaotacCSDL();
        }

        public string taoMaMoi()
        {
            return db.TaoMaTuDong("DonHang", "MaDH", "DH", 3);
        }

        public DataTable getDSDonHang(string trangThaiGiaoHang = "")
        {
            string sql = @"SELECT dh.MaDH, dh.NgayLap, kh.MaKH, kh.TenKH, nv.MaNV, nv.HoTenNV, d.SLD,
                                  dh.TongTien, dh.GiamGia, dh.HinhThucThanhToan, dh.TrangThaiThanhToan,
                                  dh.TrangThaiGiaoHang, dh.DiaChiGiao, dh.NgayGiao
                           FROM DonHang dh
                           INNER JOIN Dat d ON dh.MaDH = d.MaDH
                           INNER JOIN KhachHang kh ON d.MaKH = kh.MaKH
                           INNER JOIN NhanVien nv ON dh.MaNV = nv.MaNV";
            if (string.IsNullOrEmpty(trangThaiGiaoHang) || trangThaiGiaoHang == "Tất cả")
                return db.Execute(sql + " ORDER BY dh.NgayLap DESC, dh.MaDH DESC");
            return db.Execute(sql + " WHERE dh.TrangThaiGiaoHang = @tt ORDER BY dh.NgayLap DESC, dh.MaDH DESC",
                ThaotacCSDL.P("@tt", trangThaiGiaoHang));
        }

        public DataTable getChiTietDonHang(string maDH)
        {
            string sql = @"SELECT ct.MaSP, sp.TenSP, sp.DonViTinh, sp.DonGia, ct.SLSanPham, sp.DonGia * ct.SLSanPham AS ThanhTien
                           FROM ChiTietDonHang ct
                           INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           WHERE ct.MaDH = @ma ORDER BY ct.MaSP";
            return db.Execute(sql, ThaotacCSDL.P("@ma", maDH));
        }

        static void Run(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddRange(ps);
                cmd.ExecuteNonQuery();
            }
        }

        // Tao don hang: DonHang + Dat (khach dat) + ChiTietDonHang (Chua) trong 1 giao dich.
        // Ton kho duoc tru boi trigger trg_ChiTietDonHang_TruKho; TongTien tinh lai theo don gia hien tai.
        public void taoDonHang(string maDH, DateTime ngayLap, decimal giamGia, string hinhThuc,
                               string ttThanhToan, string ttGiaoHang, string diaChiGiao,
                               DateTime? ngayGiao, string maKH, string maNV, DataTable gioHang)
        {
            using (SqlConnection conn = new SqlConnection(ThaotacCSDL.ChuoiKetNoi))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        Run(conn, tran,
                            @"INSERT INTO DonHang (MaDH, NgayLap, TongTien, GiamGia, HinhThucThanhToan, TrangThaiThanhToan,
                                                   TrangThaiGiaoHang, DiaChiGiao, NgayGiao, MaNV)
                              VALUES (@ma, @ngayLap, 0, @giamGia, @hinhThuc, @ttTT, @ttGH, @diaChi, @ngayGiao, @maNV)",
                            ThaotacCSDL.P("@ma", maDH),
                            ThaotacCSDL.P("@ngayLap", ngayLap),
                            ThaotacCSDL.P("@giamGia", giamGia),
                            ThaotacCSDL.P("@hinhThuc", hinhThuc),
                            ThaotacCSDL.P("@ttTT", ttThanhToan),
                            ThaotacCSDL.P("@ttGH", ttGiaoHang),
                            ThaotacCSDL.P("@diaChi", diaChiGiao),
                            ThaotacCSDL.P("@ngayGiao", ngayGiao.HasValue ? (object)ngayGiao.Value : null),
                            ThaotacCSDL.P("@maNV", maNV));

                        Run(conn, tran, "INSERT INTO Dat (MaDH, MaKH, SLD) VALUES (@ma, @maKH, 0)",
                            ThaotacCSDL.P("@ma", maDH), ThaotacCSDL.P("@maKH", maKH));

                        foreach (DataRow row in gioHang.Rows)
                        {
                            Run(conn, tran, "INSERT INTO ChiTietDonHang (MaDH, MaSP, SLSanPham) VALUES (@ma, @maSP, @sl)",
                                ThaotacCSDL.P("@ma", maDH),
                                ThaotacCSDL.P("@maSP", row["MaSP"].ToString()),
                                ThaotacCSDL.P("@sl", Convert.ToInt32(row["SLSanPham"])));
                        }

                        Run(conn, tran,
                            @"UPDATE DonHang
                              SET TongTien = ROUND(ISNULL((SELECT SUM(ct.SLSanPham * sp.DonGia)
                                                           FROM ChiTietDonHang ct INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                                                           WHERE ct.MaDH = @ma), 0) * (1 - GiamGia / 100.0), 0)
                              WHERE MaDH = @ma",
                            ThaotacCSDL.P("@ma", maDH));

                        Run(conn, tran,
                            "UPDATE Dat SET SLD = ISNULL((SELECT SUM(SLSanPham) FROM ChiTietDonHang WHERE MaDH = @ma), 0) WHERE MaDH = @ma",
                            ThaotacCSDL.P("@ma", maDH));

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public void capNhatTrangThai(string maDH, string ttThanhToan, string ttGiaoHang, DateTime? ngayGiao)
        {
            string sql = @"UPDATE DonHang
                           SET TrangThaiThanhToan = @ttTT, TrangThaiGiaoHang = @ttGH, NgayGiao = @ngayGiao
                           WHERE MaDH = @ma";
            db.ExecuteNonQuery(sql,
                ThaotacCSDL.P("@ttTT", ttThanhToan),
                ThaotacCSDL.P("@ttGH", ttGiaoHang),
                ThaotacCSDL.P("@ngayGiao", ngayGiao.HasValue ? (object)ngayGiao.Value : null),
                ThaotacCSDL.P("@ma", maDH));
        }
    }
}
