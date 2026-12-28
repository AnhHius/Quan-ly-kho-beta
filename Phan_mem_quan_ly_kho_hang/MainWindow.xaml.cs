using System.Windows;
using Phan_mem_quan_ly_kho_hang.DangNhap_PhanQuyen;
using Phan_mem_quan_ly_kho_hang.KetNoiCSDL;

namespace Phan_mem_quan_ly_kho_hang
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            TxtNguoiDung.Text = $"Xin chào, {PhienLamViec.HoTen} ({PhienLamViec.VaiTro})";

            // Ví dụ phân quyền: chỉ Admin mới thấy nút "Quản lý người dùng"
            BtnQuanLyNguoiDung.Visibility =
                PhienLamViec.LaAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            PhienLamViec.DangXuat();

            var cuaSoDangNhap = new DangNhapWindow();
            cuaSoDangNhap.Show();
            Close();
        }
    }
}
