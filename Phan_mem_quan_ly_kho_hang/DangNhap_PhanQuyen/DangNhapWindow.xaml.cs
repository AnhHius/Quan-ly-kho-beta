using System.Net.Http.Json;
using System.Windows;
using Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

namespace Phan_mem_quan_ly_kho_hang.DangNhap_PhanQuyen;

public partial class DangNhapWindow : Window
{
    public DangNhapWindow()
    {
        InitializeComponent();
    }

    private async void BtnDangNhap_Click(object sender, RoutedEventArgs e)
    {
        TxtThongBao.Text = string.Empty;

        string maCongTy = TxtMaCongTy.Text.Trim();
        string tenDangNhap = TxtTenDangNhap.Text.Trim();
        string matKhau = TxtMatKhau.Password;

        if (string.IsNullOrEmpty(maCongTy) || string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
        {
            TxtThongBao.Text = "Vui lòng nhập đầy đủ Mã công ty, Tài khoản và Mật khẩu.";
            return;
        }

        BtnDangNhap.IsEnabled = false;
        try
        {
            var response = await ApiClient.Http.PostAsJsonAsync("api/Auth/login", new
            {
                MaCongTy = maCongTy,
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau
            });

            if (response.IsSuccessStatusCode)
            {
                var ketQua = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (ketQua is null)
                {
                    TxtThongBao.Text = "Phản hồi từ server không hợp lệ.";
                    return;
                }

                // Lưu phiên làm việc dùng chung cho cả app
                PhienLamViec.HoTen = ketQua.HoTen;
                PhienLamViec.VaiTro = ketQua.VaiTro;
                PhienLamViec.OrganizationId = ketQua.OrganizationId;
                ApiClient.GanToken(ketQua.Token);

                var cuaSoChinh = new MainWindow();
                cuaSoChinh.Show();
                Close();
            }
            else
            {
                var loi = await response.Content.ReadFromJsonAsync<LoginErrorDto>();
                TxtThongBao.Text = loi?.Message ?? "Đăng nhập thất bại.";
            }
        }
        catch (HttpRequestException)
        {
            TxtThongBao.Text = "Không kết nối được tới server. Kiểm tra lại API đã chạy chưa (http://localhost:5188).";
        }
        finally
        {
            BtnDangNhap.IsEnabled = true;
        }
    }
}
