using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public static class TienIch
    {
        public static bool LaQuanLy
        {
            get { return UserSession.ChucVu.Contains("Quản lý"); }
        }

        public static void BaoLoi(Exception ex)
        {
            string msg = ex.Message;
            if (ex is SqlException sql)
            {
                if (sql.Message.Contains("CK_SanPham_SoLuongTon"))
                    msg = "Không đủ số lượng tồn kho!";
                else if (sql.Number == 547)
                    msg = "Không thể thực hiện vì dữ liệu đang được sử dụng ở nơi khác hoặc vi phạm ràng buộc!\r\n(" + sql.Message + ")";
                else if (sql.Number == 2627 || sql.Number == 2601)
                    msg = "Dữ liệu bị trùng (mã hoặc tên đăng nhập đã tồn tại)!";
            }
            MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
