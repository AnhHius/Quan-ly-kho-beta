using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKho.Api.Data;
using QuanLyKho.Api.Models;
using QuanLyKho.Api.Services;

namespace QuanLyKho.Api.Controllers;

// CHỈ DÙNG TRONG DEV để tạo nhanh 1 công ty + 1 tài khoản Admin đầu tiên, phục vụ test đăng nhập.
// Xoá controller này (hoặc chặn hẳn) trước khi đưa app lên môi trường thật.
[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly CatalogDbContext _catalogDb;
    private readonly TenantResolver _tenantResolver;
    private readonly IWebHostEnvironment _env;

    public SeedController(CatalogDbContext catalogDb, TenantResolver tenantResolver, IWebHostEnvironment env)
    {
        _catalogDb = catalogDb;
        _tenantResolver = tenantResolver;
        _env = env;
    }

    public class SeedRequest
    {
        public string MaCongTy { get; set; } = string.Empty;
        public string TenCongTy { get; set; } = string.Empty;

        // Để trống thì dùng tạm chung connection string với CatalogConnection (đủ để test ngay).
        // Khi có CSDL Neon riêng cho từng công ty, điền connection string thật vào đây.
        public string? ConnectionString { get; set; }

        public string TenDangNhapAdmin { get; set; } = "admin";
        public string MatKhauAdmin { get; set; } = "Admin@123";
        public string HoTenAdmin { get; set; } = "Quản trị viên";
    }

    [HttpPost("seed-demo")]
    public async Task<IActionResult> SeedDemo(SeedRequest req, [FromServices] IConfiguration config)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var daTonTai = await _catalogDb.Organizations.AnyAsync(o => o.MaCongTy == req.MaCongTy);
        if (daTonTai)
            return BadRequest(new { message = "Mã công ty này đã tồn tại." });

        string connStr = string.IsNullOrWhiteSpace(req.ConnectionString)
            ? config.GetConnectionString("CatalogConnection")!
            : req.ConnectionString;

        var org = new Organization
        {
            MaCongTy = req.MaCongTy,
            Name = req.TenCongTy,
            ConnectionString = connStr
        };
        _catalogDb.Organizations.Add(org);
        await _catalogDb.SaveChangesAsync();

        await using var tenantDb = _tenantResolver.TaoTenantDbContext(connStr);

        // Lưu ý: EnsureCreatedAsync() KHÔNG tạo thêm bảng nếu CSDL đã tồn tại sẵn (vd dùng chung
        // CatalogConnection đã có bảng Organizations), nên ở đây tự tạo bảng NguoiDungs bằng SQL
        // nếu chưa có — chỉ để seed nhanh lúc dev. Khi mỗi công ty có CSDL Neon riêng (trống hoàn
        // toàn), nên dùng "dotnet ef migrations add" cho TenantDbContext thay cho cách này.
        await tenantDb.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""NguoiDungs"" (
                ""Id"" SERIAL PRIMARY KEY,
                ""HoTen"" text NOT NULL,
                ""TenDangNhap"" text NOT NULL,
                ""MatKhauHash"" text NOT NULL,
                ""VaiTro"" integer NOT NULL,
                ""DangHoatDong"" boolean NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL
            );");

        var admin = new NguoiDung
        {
            HoTen = req.HoTenAdmin,
            TenDangNhap = req.TenDangNhapAdmin,
            MatKhauHash = AuthService.HashMatKhau(req.MatKhauAdmin),
            VaiTro = VaiTro.Admin,
            DangHoatDong = true
        };
        tenantDb.NguoiDungs.Add(admin);
        await tenantDb.SaveChangesAsync();

        return Ok(new
        {
            message = "Đã tạo công ty + tài khoản Admin. Dùng thông tin này để đăng nhập.",
            maCongTy = req.MaCongTy,
            tenDangNhap = req.TenDangNhapAdmin,
            matKhau = req.MatKhauAdmin
        });
    }
}
