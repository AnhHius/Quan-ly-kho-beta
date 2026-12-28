namespace Phan_mem_quan_ly_kho_hang.DangNhap_PhanQuyen;

// Phải khớp với QuanLyKho.Api/DTOs/LoginResponse.cs bên API.
public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public int OrganizationId { get; set; }
}

public class LoginErrorDto
{
    public string Message { get; set; } = string.Empty;
}
