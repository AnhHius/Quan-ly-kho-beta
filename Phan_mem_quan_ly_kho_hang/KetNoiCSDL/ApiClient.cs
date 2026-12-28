using System.Net.Http;
using System.Net.Http.Headers;

namespace Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

// Dùng CHUNG cho cả 4 nhóm: mọi màn hình gọi API đều dùng ApiClient.Http.
// Đổi BaseAddress ở đây duy nhất 1 chỗ khi deploy thật (không sửa rải rác trong code).
public static class ApiClient
{
    public static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("http://localhost:5188/")
    };

    // Gọi sau khi đăng nhập thành công để các request sau tự động kèm token.
    public static void GanToken(string token)
    {
        Http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // Gọi khi đăng xuất.
    public static void XoaToken()
    {
        Http.DefaultRequestHeaders.Authorization = null;
    }
}
