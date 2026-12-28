using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyKho.Api.Data;
using QuanLyKho.Api.Services;

namespace QuanLyKho.Api.Controllers;

// Controller gốc dùng cho TẤT CẢ các API cần đọc/ghi dữ liệu RIÊNG của 1 công ty
// (hàng hóa, phiếu nhập, phiếu xuất, báo cáo...).
//
// Cách dùng (cho nhóm 2, 3, 4): kế thừa class này thay vì ControllerBase.
// Không cần tự lo việc chọn đúng CSDL công ty — [Authorize] + TenantMiddleware
// (đã code ở nhóm 1) tự động gán đúng TenantDb theo công ty của người đang đăng nhập.
//
// Ví dụ xem file ViDuMauController.cs cùng thư mục này.
[ApiController]
[Authorize] // bắt buộc phải đăng nhập (có JWT hợp lệ) mới gọi được các API kế thừa từ đây
public abstract class TenantControllerBase : ControllerBase
{
    protected readonly TenantDbContext TenantDb;
    protected readonly CurrentTenant CurrentTenant;

    protected TenantControllerBase(TenantDbContext tenantDb, CurrentTenant currentTenant)
    {
        TenantDb = tenantDb;
        CurrentTenant = currentTenant;
    }

    // Id công ty hiện tại (lấy từ JWT của người đang đăng nhập), dùng khi cần ghi log, lọc thêm, v.v.
    protected int OrganizationId => CurrentTenant.OrganizationId
        ?? throw new InvalidOperationException("Không xác định được công ty của người dùng hiện tại.");

    // Id người dùng hiện tại (từ JWT), dùng khi cần lưu "người tạo phiếu", "người duyệt", v.v.
    protected int NguoiDungId => int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

    protected string VaiTro => User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
}
