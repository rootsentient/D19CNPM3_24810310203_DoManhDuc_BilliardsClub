# BilliardsClub — Hệ thống quản lý câu lạc bộ bida

**Sinh viên:** Đỗ Mạnh Đức  
**MSSV:** 24810310203  
**Mã lớp:** D19CNPM3

## 1. Báo cáo tổng kết

Phần mềm desktop hỗ trợ nhân viên câu lạc bộ theo dõi bàn bida, mở bàn, gọi dịch vụ, thanh toán và quản lý hàng tồn kho. Quản lý có thể thống kê doanh thu, hiệu suất bàn, dịch vụ bán chạy và các mặt hàng cần nhập thêm.

**Công nghệ:** C# WinForms (.NET 8), SQL Server, ADO.NET (`Microsoft.Data.SqlClient`), kiến trúc ba lớp GUI – BUS – DAL và DTO dùng để truyền dữ liệu.

| Chức năng | Mô tả |
| --- | --- |
| Sơ đồ bàn | Màu xanh: trống; màu vàng: đang chơi, có đồng hồ đếm thời gian thực. |
| Mở bàn | Tạo hóa đơn đang chơi và lưu giá giờ tại thời điểm mở bàn. |
| Gọi dịch vụ | Chọn món và số lượng, hiển thị chi tiết bằng DataGridView, tự giảm kho; hủy số lượng đã gọi sẽ hoàn kho. |
| Thanh toán | Tính phút chơi, tiền giờ, tiền dịch vụ; chốt hóa đơn và giải phóng bàn trong SqlTransaction. |
| Quản lý menu | Thêm, sửa, ngừng bán, nhập/điều chỉnh tồn kho, đặt ngưỡng cảnh báo. |
| Báo cáo | Doanh thu theo ngày, cơ cấu tiền giờ/dịch vụ, hiệu suất bàn, món bán chạy và cảnh báo tồn kho. |

### Kiến trúc và dữ liệu

```mermaid
flowchart TD
    GUI[GUI - WinForms] --> BUS[BUS - Nghiệp vụ và kiểm tra dữ liệu]
    BUS --> DAL[DAL - ADO.NET và SqlTransaction]
    DAL --> DB[(SQL Server - BilliardsDB)]
    GUI -.-> DTO[DTO - Đối tượng dữ liệu]
    BUS -.-> DTO
    DAL -.-> DTO
```

```mermaid
erDiagram
    BanBida ||--o{ HoaDon : su_dung
    HoaDon ||--o{ ChiTietHoaDon : bao_gom
    MenuDichVu ||--o{ ChiTietHoaDon : duoc_goi
    BanBida {
        int MaBan PK
        string TenBan
        decimal GiaGio
    }
    HoaDon {
        int MaHD PK
        int MaBan FK
        datetime BatDau
        datetime KetThuc
        decimal GiaGio
        int SoPhut
        decimal TienGio
        decimal TienDichVu
        string TrangThai
    }
    MenuDichVu {
        int MaDV PK
        string TenDV
        decimal DonGia
        int TonKho
        int NguongCanhBao
        boolean DangBan
    }
    ChiTietHoaDon {
        int MaCT PK
        int MaHD FK
        int MaDV FK
        int SoLuong
        decimal DonGia
    }
```

### Quy tắc nghiệp vụ

- Mỗi bàn chỉ có tối đa một hóa đơn đang chơi; SQL Server đảm bảo bằng chỉ mục unique có điều kiện.
- Giá giờ và giá món được lưu tại thời điểm phát sinh để thay đổi giá menu không làm thay đổi tiền đã gọi.
- Tính tiền theo phút, làm tròn lên phút tiếp theo, tối thiểu 1 phút; tiền giờ làm tròn đến đồng. Ví dụ: 65 phút × 60.000 đ/giờ = 65.000 đ; thêm hai chai nước suối 10.000 đ/chai thì tổng 85.000 đ.
- Khi gọi dịch vụ, cập nhật tồn kho và chi tiết hóa đơn trong cùng transaction. Không cho phép tồn kho âm. Hủy số lượng món sẽ hoàn kho.
- Thanh toán dùng thời gian SQL Server, cập nhật hóa đơn và trạng thái trong transaction; nếu lỗi, rollback. Trạng thái bàn được suy ra từ hóa đơn đang chơi nên không cần cập nhật một cột trạng thái bàn riêng.
- Doanh thu chỉ tính hóa đơn đã thanh toán trong khoảng ngày đã chọn. Hiệu suất bàn = số phút thực tế của các phiên đã thanh toán trong khoảng lọc (cắt phần trước ngày bắt đầu) / tổng số phút 24 giờ/ngày × 100%. Đây là quy ước báo cáo, không phải tỷ lệ theo giờ mở cửa thực tế. Cảnh báo kho phản ánh số lượng hiện tại.

## 2. Hướng dẫn cài đặt và chạy

### Yêu cầu

- Windows, Visual Studio 2022 (17.8 trở lên) với workload **.NET desktop development** và .NET 8 SDK.
- SQL Server Express hoặc Developer và SQL Server Management Studio (SSMS).
- Internet khi restore gói NuGet lần đầu.

### Bước 1 — Tạo cơ sở dữ liệu

1. Mở SSMS, kết nối SQL Server bằng Windows Authentication. Ghi nhớ chính xác **Server name**.
2. Chọn File → Open → File, mở `Database/ScriptDB.sql`.
3. Nhấn Execute (F5). Script tạo `BilliardsDB`, 4 bảng, ràng buộc, 8 bàn và 6 dịch vụ mẫu. Script không xóa dữ liệu khi chạy lại.
4. Refresh mục Databases, kiểm tra BilliardsDB → Tables.

### Bước 2 — Kết nối ứng dụng

Mở `src/GUI/connection.txt`. Mặc định sử dụng SQL Server Express cục bộ:

```text
Server=.\SQLEXPRESS;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5;
```

Nếu Server name trong SSMS là tên khác, thay phần `.\SQLEXPRESS` bằng đúng tên đó. Ví dụ instance mặc định có thể là `localhost` hoặc `.`. Giữ Windows Authentication để không lưu mật khẩu lên GitHub. Có thể dùng biến môi trường `BILLIARDS_CONNECTION` hoặc file `connection.local.txt` cạnh file exe để ghi đè cấu hình cục bộ. Không commit mật khẩu.

### Bước 3 — Khởi chạy

1. Mở `src/BilliardsClub.sln` bằng Visual Studio.
2. Chờ NuGet restore hoàn tất. Nếu cần chọn Build → Restore NuGet Packages từ menu chuột phải Solution.
3. Chuột phải project GUI → Set as Startup Project.
4. Build → Build Solution; nhấn F5 hoặc Ctrl+F5.

Có thể chạy bằng PowerShell tại thư mục gốc trên Windows:

```powershell
dotnet restore src/BilliardsClub.sln
dotnet build src/BilliardsClub.sln
dotnet run --project src/GUI/GUI.csproj
```

## 3. Kịch bản kiểm thử và quay demo

Các trường hợp dưới đây là kế hoạch kiểm thử, chưa phải kết quả đã chạy thực tế. Chạy trên Windows và SQL Server rồi đối chiếu.

| STT | Thao tác | Kết quả mong đợi |
| --- | --- | --- |
| 1 | Chọn Bàn 01, nhấn Mở bàn | Bàn chuyển vàng, đồng hồ tăng mỗi giây. |
| 2 | Gọi 2 nước suối | Chi tiết có 2 món, tiền dịch vụ 20.000 đ, kho giảm 2. |
| 3 | Gọi món có số lượng vượt kho | Hiện thông báo, kho và chi tiết không thay đổi. |
| 4 | Chọn dòng nước suối, hủy 1 | Số lượng giảm 1, kho tăng 1. |
| 5 | Thanh toán | Tiền giờ cộng dịch vụ, hóa đơn chốt, bàn trở về xanh. |
| 6 | Báo cáo / Thống kê | Hóa đơn vừa thanh toán xuất hiện ở ngày hiện tại. |
| 7 | Tab dịch vụ bán chạy và tồn kho | Hiển thị món đã bán; khoai tây chiên mẫu có cảnh báo tồn kho 3 ≤ 5. |
| 8 | Quản lý menu, chọn món, điều chỉnh kho | Kho thay đổi; từ chối nếu kết quả âm. |
| 9 | Đóng rồi mở lại ứng dụng khi có bàn đang chơi | Khôi phục phiên từ SQL Server, tiếp tục đồng hồ. |

## 4. Ảnh chụp màn hình chức năng

Chụp từ chương trình đang chạy, lưu đúng tên vào thư mục `docs/`. Các ảnh hiện chưa được tạo vì cần chạy WinForms thực tế; không dùng ảnh giả làm minh chứng. Sau khi bổ sung ảnh, bỏ dấu chú thích HTML quanh từng dòng Markdown dưới đây để hiển thị ảnh trên GitHub.

| Tệp ảnh cần bổ sung | Nội dung |
| --- | --- |
| `docs/01_so_do_ban.png` | Sơ đồ bàn có bàn trống và đang đếm giờ |
| `docs/02_goi_dich_vu.png` | Gọi đồ uống và bảng chi tiết |
| `docs/03_thanh_toan.png` | Cửa sổ xác nhận thanh toán |
| `docs/04_bao_cao_doanh_thu.png` | Doanh thu, cơ cấu doanh thu, hiệu suất bàn |
| `docs/05_canh_bao_ton_kho.png` | Dịch vụ bán chạy và cảnh báo kho |

<!-- ![Sơ đồ bàn](docs/01_so_do_ban.png) -->
<!-- ![Gọi dịch vụ](docs/02_goi_dich_vu.png) -->
<!-- ![Thanh toán](docs/03_thanh_toan.png) -->
<!-- ![Báo cáo doanh thu](docs/04_bao_cao_doanh_thu.png) -->
<!-- ![Cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png) -->

## 5. Video demo

**Link video:** Chưa bổ sung. Quay màn hình thực tế theo kịch bản ở mục 3, tải lên YouTube (Unlisted) hoặc Google Drive (cho phép người có link xem) rồi dán đường dẫn vào đây.



