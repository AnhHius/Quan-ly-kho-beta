using Microsoft.AspNetCore.Mvc;
using QuanLyKho.Api.DTOs;
using QuanLyKho.Api.Services;

namespace QuanLyKho.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.DangNhapAsync(request.MaCongTy, request.TenDangNhap, request.MatKhau);
        if (result is null)
            return Unauthorized(new { message = "Mã công ty, tài khoản hoặc mật khẩu không đúng." });

        return Ok(result);
    }
}
