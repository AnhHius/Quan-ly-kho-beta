namespace QuanLyKho.Api.Models;

public enum VaiTro
{
    Admin,
    NhanVien
}

// Bảng này nằm trong CSDL RIÊNG của từng công ty (TenantDbContext),
// không nằm trong CatalogDbContext (CSDL trung tâm chỉ chứa danh sách Organizations).
public class NguoiDung
{
    public int Id { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public VaiTro VaiTro { get; set; } = VaiTro.NhanVien;
    public bool DangHoatDong { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
