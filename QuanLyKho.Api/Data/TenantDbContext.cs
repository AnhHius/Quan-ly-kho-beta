using Microsoft.EntityFrameworkCore;
using QuanLyKho.Api.Models;

namespace QuanLyKho.Api.Data;

// DbContext này KHÔNG có 1 connection string cố định.
// Connection string được quyết định lúc runtime (xem CurrentTenant + Program.cs),
// dựa vào công ty mà người dùng đang đăng nhập.
public class TenantDbContext : DbContext
{
    public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options)
    {
    }

    public DbSet<NguoiDung> NguoiDungs { get; set; }

    // Nhóm 2 (Nhập kho), nhóm 3 (Xuất kho) sẽ thêm DbSet của họ vào đây, ví dụ:
    // public DbSet<HangHoa> HangHoas { get; set; }
    // public DbSet<PhieuNhap> PhieuNhaps { get; set; }
    // public DbSet<PhieuXuat> PhieuXuats { get; set; }
}
