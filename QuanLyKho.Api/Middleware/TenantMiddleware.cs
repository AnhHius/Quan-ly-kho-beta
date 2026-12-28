using QuanLyKho.Api.Services;

namespace QuanLyKho.Api.Middleware;

// Chạy SAU UseAuthentication/UseAuthorization: đọc claim "OrganizationId" trong JWT
// (được AuthService gán lúc đăng nhập), tra ra connection string của công ty đó,
// rồi đổ vào CurrentTenant (scoped) để TenantDbContext tự dùng đúng CSDL công ty
// — các Controller của nhóm 2/3/4 không cần tự xử lý việc chọn CSDL.
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantResolver tenantResolver, CurrentTenant currentTenant)
    {
        var orgClaim = context.User.FindFirst("OrganizationId")?.Value;

        if (int.TryParse(orgClaim, out int organizationId))
        {
            var org = await tenantResolver.TimCongTyTheoIdAsync(organizationId);
            if (org is not null)
            {
                currentTenant.OrganizationId = org.Id;
                currentTenant.ConnectionString = org.ConnectionString;
            }
        }

        await _next(context);
    }
}
