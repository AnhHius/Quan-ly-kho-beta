using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyKho.Api.DTOs;
using QuanLyKho.Api.Models;

namespace QuanLyKho.Api.Services;

public class AuthService
{
    private readonly TenantResolver _tenantResolver;
    private readonly IConfiguration _config;

    public AuthService(TenantResolver tenantResolver, IConfiguration config)
    {
        _tenantResolver = tenantResolver;
        _config = config;
    }

    // Trả về null nếu sai mã công ty, sai tài khoản, sai mật khẩu, hoặc tài khoản bị khóa.
    // Không nói rõ sai ở đâu để tránh lộ thông tin (dò tài khoản/công ty tồn tại hay không).
    public async Task<LoginResponse?> DangNhapAsync(string maCongTy, string tenDangNhap, string matKhau)
    {
        var org = await _tenantResolver.TimCongTyAsync(maCongTy);
        if (org is null)
            return null;

        await using var tenantDb = _tenantResolver.TaoTenantDbContext(org.ConnectionString);

        var nguoiDung = await tenantDb.NguoiDungs
            .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.DangHoatDong);

        if (nguoiDung is null)
            return null;

        bool matKhauDung = BCrypt.Net.BCrypt.Verify(matKhau, nguoiDung.MatKhauHash);
        if (!matKhauDung)
            return null;

        string token = TaoToken(nguoiDung, org.Id);

        return new LoginResponse
        {
            Token = token,
            HoTen = nguoiDung.HoTen,
            VaiTro = nguoiDung.VaiTro.ToString(),
            OrganizationId = org.Id
        };
    }

    // Dùng khi tạo tài khoản Admin đầu tiên cho 1 công ty (seed) hoặc khi Admin tạo nhân viên mới.
    public static string HashMatKhau(string matKhau) => BCrypt.Net.BCrypt.HashPassword(matKhau);

    private string TaoToken(NguoiDung nguoiDung, int organizationId)
    {
        var jwtKey = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Thiếu cấu hình Jwt:Key trong appsettings (xem appsettings.Development.json).");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, nguoiDung.Id.ToString()),
            new Claim(ClaimTypes.Name, nguoiDung.HoTen),
            new Claim(ClaimTypes.Role, nguoiDung.VaiTro.ToString()),
            new Claim("OrganizationId", organizationId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: "QuanLyKho.Api",
            audience: "QuanLyKho.Client",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
