namespace QuanLyKho.Api.Services;

// Service scoped-per-request: lưu lại công ty (tenant) của request hiện tại,
// được TenantMiddleware điền vào sau khi đọc JWT token.
public class CurrentTenant
{
    public int? OrganizationId { get; set; }
    public string? ConnectionString { get; set; }

    public bool DaXacDinh => OrganizationId is not null && !string.IsNullOrEmpty(ConnectionString);
}
