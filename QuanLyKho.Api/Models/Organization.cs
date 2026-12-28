namespace QuanLyKho.Api.Models;

public class Organization
{
    public int Id { get; set; }

    // Mã công ty ngắn gọn, không dấu, dùng khi đăng nhập (vd: "CTY01")
    public string MaCongTy { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    // Chuỗi kết nối tới CSDL (Neon) RIÊNG của công ty này, nơi lưu NguoiDung, HangHoa, PhieuNhap, PhieuXuat...
    public string ConnectionString { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}