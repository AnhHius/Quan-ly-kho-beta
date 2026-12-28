namespace Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

// Lưu thông tin người đang đăng nhập cho cả phiên làm việc (session) của app.
// Nhóm 2/3/4 đọc PhienLamViec.VaiTro để ẩn/hiện chức năng, không cần tự quản lý đăng nhập.
public static class PhienLamViec
{
    public static string HoTen { get; set; } = string.Empty;
    public static string VaiTro { get; set; } = string.Empty; // "Admin" hoặc "NhanVien"
    public static int OrganizationId { get; set; }

    public static bool DaDangNhap => !string.IsNullOrEmpty(HoTen);
    public static bool LaAdmin => VaiTro == "Admin";

    public static void DangXuat()
    {
        HoTen = string.Empty;
        VaiTro = string.Empty;
        OrganizationId = 0;
        ApiClient.XoaToken();
    }
}
