using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKho.Api.Data;
using QuanLyKho.Api.Services;

namespace QuanLyKho.Api.Controllers;

// FILE MẪU cho nhóm 2 (Nhập kho), nhóm 3 (Xuất kho), nhóm 4 (Dashboard) tham khảo cách viết
// controller mới. Có thể xóa file này sau khi mọi người đã hiểu cách dùng.
//
// Quy tắc: mọi controller cần đọc/ghi dữ liệu của công ty -> kế thừa TenantControllerBase,
// KHÔNG cần tự truyền connection string hay tự lọc theo OrganizationId cho DbSet
// (vì TenantDb đã tự trỏ đúng CSDL công ty rồi).
[Route("api/[controller]")]
public class ViDuMauController : TenantControllerBase
{
    public ViDuMauController(TenantDbContext tenantDb, CurrentTenant currentTenant)
        : base(tenantDb, currentTenant)
    {
    }

    // Gọi thử: GET /api/ViDuMau/thong-tin-cua-toi  (kèm header Authorization: Bearer {token})
    [HttpGet("thong-tin-cua-toi")]
    public IActionResult ThongTinCuaToi()
    {
        return Ok(new
        {
            organizationId = OrganizationId,
            nguoiDungId = NguoiDungId,
            vaiTro = VaiTro,
            ghiChu = "Nếu thấy đúng OrganizationId của công ty mình vừa đăng nhập, nghĩa là multi-tenant đã hoạt động đúng."
        });
    }

    // Ví dụ: chỉ Admin mới gọi được (phân quyền theo vai trò)
    [HttpGet("chi-admin-xem-duoc")]
    [Authorize(Roles = "Admin")]
    public IActionResult ChiAdminXemDuoc()
    {
        return Ok(new { message = "Bạn là Admin nên mới thấy được dữ liệu này." });
    }

    // Ví dụ: đọc danh sách người dùng trong CHÍNH công ty mình (tự động đúng công ty nhờ TenantDb)
    [HttpGet("danh-sach-nguoi-dung")]
    public async Task<IActionResult> DanhSachNguoiDung()
    {
        var ds = await TenantDb.NguoiDungs
            .Select(u => new { u.Id, u.HoTen, u.TenDangNhap, VaiTro = u.VaiTro.ToString() })
            .ToListAsync();
        return Ok(ds);
    }
}
