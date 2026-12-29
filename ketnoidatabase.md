# Hướng dẫn kết nối phần mềm quản lý kho (WPF) với API

Dựa trên cấu trúc trong `Quan-ly-kho-beta-main.zip`, dự án của bạn đã được dựng sẵn đúng khung **WPF gọi API** — bạn không cần cho WPF kết nối thẳng vào Neon PostgreSQL.

---

## 1. Các file cầu nối đã có sẵn trong project

### Bên WPF (`Phan_mem_quan_ly_kho_hang`)
* `KetNoiCSDL/ApiClient.cs` — nơi gửi yêu cầu HTTP (`GET`, `POST`, `PUT`, `DELETE`) sang API.
* `KetNoiCSDL/PhienLamViec.cs` — nơi lưu thông tin phiên sau khi đăng nhập (token, user, tenant).
* `DangNhap_PhanQuyen/DangNhapWindow.xaml.cs` và `LoginResponseDto.cs` — màn hình đăng nhập và model nhận dữ liệu trả về từ API.

### Bên Backend (`QuanLyKho.Api`)
* `Controllers/AuthController.cs` và `DTOs/LoginResponse.cs` — xử lý đăng nhập.
* `Middleware/TenantMiddleware.cs`, `Services/TenantResolver.cs`, `Controllers/TenantControllerBase.cs` — xác định đúng công ty/kho (tenant) cho từng request.
* `Controllers/ViDuMauController.cs` — mẫu controller nghiệp vụ để các module sau làm theo.

---

## 2. Khi build xong, WPF sẽ kết nối với API theo 3 bước

1. **Xác định địa chỉ (`BaseAddress`) cho `ApiClient.cs`:**
   * **Nếu chạy API trên Codespaces:** dùng URL công khai của cổng `5188` (ví dụ `https://<ten-codespace>-5188.app.github.dev/`). Nhớ chuyển quyền hiển thị (*Visibility*) của cổng `5188` trong tab **Ports** sang **Public**, nếu để *Private* thì app WPF bên ngoài sẽ bị chặn.
   * **Nếu chạy cả API lẫn WPF trên máy Windows:** dùng `http://localhost:5188/`.
   * *(Lưu ý: chỉ cần sửa địa chỉ API ở đúng 1 chỗ trong `ApiClient.cs` — tất cả màn hình khác gọi chung qua nó).*

2. **Đăng nhập để lấy quyền truy cập:**
   * Khi mở app, `DangNhapWindow.xaml.cs` gọi sang `AuthController` thông qua `ApiClient.cs`.
   * API trả về dữ liệu khớp với `LoginResponseDto.cs`, sau đó app lưu token/thông tin phiên vào `PhienLamViec.cs`.

3. **Các chức năng nghiệp vụ gọi API chung qua `ApiClient.cs`:**
   * Khi bạn viết thêm giao diện cho `DanhMuc_Kho_HangHoa`, `NhapKho`, `XuatKho`, `Dashboard_BaoCao`, mọi thao tác lưu/xem/sửa/xóa đều gọi qua `ApiClient.cs`.
   * `ApiClient.cs` tự đính kèm token (và header định danh tenant nếu `TenantMiddleware` yêu cầu) từ `PhienLamViec.cs`.
   * Backend kiểm tra qua `TenantMiddleware.cs` → đọc/ghi dữ liệu trên Neon qua `DbContext` → trả JSON về cho WPF hiển thị.

---

## 3. Cách chạy thử cả 2 cùng lúc khi code trên Windows

Khi mở `Phan_mem_quan_ly_kho_hang.sln` bằng Visual Studio:

1. Chuột phải vào **Solution** → chọn **Configure Startup Projects...**
2. Chọn **Multiple startup projects**.
3. Đặt Action là **Start** cho cả **`QuanLyKho.Api`** và **`Phan_mem_quan_ly_kho_hang`** → bấm **OK**.
4. Mỗi lần bấm **Run (F5)**, cả API lẫn phần mềm WPF sẽ tự khởi động song song và kết nối với nhau.

---

> **Gợi ý:** Nếu bạn muốn kiểm tra xem `ApiClient.cs`, `PhienLamViec.cs` và `AuthController.cs` đã khớp URL, header và token với nhau chưa, bạn có thể dán nội dung các file đó để rà soát chi tiết.