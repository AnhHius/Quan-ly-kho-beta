using Microsoft.EntityFrameworkCore;
using QuanLyKho.Api.Data;

namespace QuanLyKho.Api.Services;

// Tra cứu công ty (Organization) trong CSDL trung tâm (CatalogDbContext)
// để lấy ra connection string CSDL riêng của công ty đó, phục vụ lúc đăng nhập.
public class TenantResolver
{
    private readonly CatalogDbContext _catalogDb;

    public TenantResolver(CatalogDbContext catalogDb)
    {
        _catalogDb = catalogDb;
    }

    public async Task<Models.Organization?> TimCongTyAsync(string maCongTy)
    {
        return await _catalogDb.Organizations
            .FirstOrDefaultAsync(o => o.MaCongTy == maCongTy);
    }

    public async Task<Models.Organization?> TimCongTyTheoIdAsync(int organizationId)
    {
        return await _catalogDb.Organizations.FindAsync(organizationId);
    }

    // Dựng 1 TenantDbContext mới, trỏ đúng tới CSDL của công ty cần dùng.
    // Dùng khi login (lúc đó chưa có JWT nên chưa thể lấy CurrentTenant từ DI).
    public TenantDbContext TaoTenantDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<TenantDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        return new TenantDbContext(options);
    }
}
