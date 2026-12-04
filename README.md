# BILLIARDS CLUB — Hệ thống quản lý bàn bida & dịch vụ giải trí

**Sinh viên:** Đỗ Mạnh Đức  
**MSSV:** 24810310203  
**Lớp:** D19CNPM3  
**Đề tài:** Bài 6.8 — Lập trình .NET

## 1. Báo cáo tổng kết

Ứng dụng desktop hỗ trợ nhân viên mở bàn, chuyển bàn, gọi dịch vụ, tính tiền tự động, thanh toán, quản lý menu và tồn kho. Chủ câu lạc bộ theo dõi doanh thu, hiệu suất khai thác bàn, khung giờ đông khách và mặt hàng cần nhập.

Công nghệ: C# WinForms (.NET 8), SQL Server, ADO.NET (`Microsoft.Data.SqlClient`), mô hình 3-Tier GUI – BUS – DAL, DTO truyền dữ liệu. Giao diện sử dụng FlowLayoutPanel, Timer, DataGridView, DataTable, SqlDataAdapter và biểu đồ GDI+ tích hợp WinForms.

| Chức năng | Triển khai |
| --- | --- |
| Sơ đồ bàn | Sinh Button động; xanh #28A745, đỏ #DC3545, xám #6C757D; Timer cập nhật mỗi giây |
| Mở bàn | Tạo hóa đơn mới bằng giờ SQL Server và cập nhật trạng thái trong transaction |
| Chuyển bàn | Chỉ sang bàn trống; giữ thời điểm bắt đầu và danh sách món |
| Gọi dịch vụ | Thêm/cộng dồn, giảm, xóa; giữ đơn giá tại lần gọi đầu; kiểm tra lượng khả dụng |
| Thanh toán | Block 15 phút hoặc tính theo thời gian thực; giảm giá tiền mặt; cập nhật hóa đơn, kho, bàn trong SqlTransaction |
| Báo cáo | KPI, doanh thu ngày, biểu đồ cột/tròn, hiệu suất bàn, khung giờ, top 5, cảnh báo tồn <= 10 và CSV |
| Quản lý menu | Thêm, sửa, xóa khi chưa có lịch sử; cập nhật tồn kho |

### Quy tắc nghiệp vụ và giả định

- Chỉ bàn trống mới được mở; bàn bảo trì không mở được. Mỗi bàn tối đa một hóa đơn chưa thanh toán (unique filtered index).
- Tồn vật lý chỉ giảm lúc thanh toán. Khi gọi món, kiểm tra tổng lượng đang giữ ở tất cả hóa đơn mở; giảm/xóa món sẽ giải phóng lượng giữ. Phụ kiện không giữ và không trừ kho.
- Tiền giờ block = max(15, ceil(phút thực/15) × 15) × giá giờ / 60. Chế độ chính xác dùng số phút thực (bao gồm phần lẻ). Tiền giờ làm tròn 2 chữ số; giảm giá từ 0 đến tổng trước giảm. Tổng trả = tiền giờ + dịch vụ – giảm giá.
- Chuyển bàn giữ giờ bắt đầu; vì đề chỉ có 4 bảng và không lưu lịch sử chuyển bàn, cả phiên dùng giá bàn đích. Báo cáo hiệu suất cũng ghi nhận bàn cuối cùng.
- Hộp thoại dùng giờ SQL Server lúc bấm Tính lại làm giờ kết thúc; xác nhận ghi đúng số tiền đã thấy. Nếu món, bàn hoặc giá đổi sau khi tính thì buộc tính lại.
- Báo cáo doanh thu và top dịch vụ chỉ tính hóa đơn đã trả tiền, theo ngày kết thúc; ngày đến tính hết ngày. KPI tổng doanh thu sau giảm, cơ cấu tiền giờ/dịch vụ trước giảm. Lượt khách là số hóa đơn. Khung giờ tính theo giờ mở bàn, gồm cả hóa đơn đang mở; nhóm 00–08h bổ sung để không bỏ dữ liệu. Số giờ khai thác là thời gian thực, không phải block.
- Ngưỡng tồn kho <= 10 áp dụng đồ ăn, đồ uống. CSV gợi ý nhập đủ 30 đơn vị (giả định bổ sung). Dữ liệu mẫu lịch sử là dữ liệu giả lập, không phải doanh thu thật.

## 2. Cấu trúc mã nguồn

```text
Database/ScriptDB.sql
src/BilliardsClub.sln
src/DTO/             # Các DTO và phiếu tính tiền
src/DAL/             # DBConnection, BanBidaDAL, HoaDonDAL, MenuDichVuDAL, ThongKeDAL
src/BUS/             # Validate và gọi DAL
src/GUI/             # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu, ChartPanel
src/GUI/connection.txt
docs/                # 5 ảnh thực tế cần chụp sau khi chạy
.gitignore
README.md
```

Luồng: GUI → BUS → DAL → SQL Server. DAL nạp DataTable bằng SqlDataAdapter; GUI dùng DataGridView với các cột khai báo thủ công. Các thao tác ghi dùng transaction serializable và khóa ứng dụng SQL Server để tránh xung đột giữa các phiên. Thanh toán rollback toàn bộ nếu bất kỳ cập nhật nào thất bại.

## 3. Hướng dẫn chạy trên Windows

1. Cài SQL Server (Express hoặc Developer), SQL Server Management Studio (SSMS) và .NET 8 SDK. Nếu dùng Visual Studio 2022, cài workload **.NET desktop development** và cập nhật bản hỗ trợ .NET 8.
2. Mở SSMS, kết nối SQL Server bằng Windows Authentication. Nhớ tên ở ô Server name, ví dụ `localhost`, `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`.
3. Mở `Database/ScriptDB.sql` trong SSMS rồi chọn **Execute** (F5), không chỉ chạy một đoạn. Script tạo `BilliardsDB`, 4 bảng, ràng buộc, index và dữ liệu mẫu; không xóa dữ liệu sẵn có. Nên dùng database mới nếu từng tạo bảng khác cấu trúc.
4. Mở `src/GUI/connection.txt`, sửa `Server=` cho giống SSMS. Mặc định:

   ```text
   Server=.\SQLEXPRESS;Database=BilliardsDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;
   ```

   Với SQL Authentication, có thể đặt biến môi trường `BILLIARDS_CONNECTION` hoặc dùng `src/GUI/connection.local.txt` (đã gitignore); không commit mật khẩu. `TrustServerCertificate=True` chỉ dành môi trường phát triển cục bộ.
5. Mở `src/BilliardsClub.sln` bằng Visual Studio, chọn GUI làm Startup Project, nhấn Ctrl+F5. Hoặc mở terminal tại thư mục gốc và chạy:

   ```powershell
   dotnet restore src/BilliardsClub.sln
   dotnet build src/BilliardsClub.sln
   dotnet run --project src/GUI/GUI.csproj
   ```

6. Nếu lỗi kết nối, kiểm tra dịch vụ SQL Server đang chạy, đúng tên instance, quyền truy cập BilliardsDB. Nếu thay connection trong thư mục source, chạy lại build để copy cấu hình.

## 4. Ảnh chụp màn hình bắt buộc

Chụp trực tiếp trên ứng dụng, lưu đúng tên trong `docs/`. Các đường dẫn bên dưới chỉ hoạt động sau khi thêm ảnh thật.

| Ảnh | Nội dung cần chụp |
| --- | --- |
| `docs/01_so_do_ban.png` | Sơ đồ đủ bàn trống, đang chơi có đồng hồ, bảo trì |
| `docs/02_goi_dich_vu.png` | Chọn bàn đang chơi, thêm ít nhất hai dịch vụ, thấy DataGridView và thành tiền |
| `docs/03_thanh_toan.png` | Hộp thoại tính tiền, tiền giờ, dịch vụ, giảm giá, tổng tiền |
| `docs/04_bao_cao_doanh_thu.png` | Tab doanh thu, KPI, biểu đồ cột/tròn và hiệu suất bàn |
| `docs/05_canh_bao_ton_kho.png` | Tab dịch vụ, top 5, khung giờ và các dòng cảnh báo đỏ |

### 01 — Sơ đồ bàn
![Sơ đồ bàn](docs/01_so_do_ban.png)
### 02 — Gọi dịch vụ
![Gọi dịch vụ](docs/02_goi_dich_vu.png)
### 03 — Thanh toán
![Thanh toán](docs/03_thanh_toan.png)
### 04 — Báo cáo doanh thu
![Doanh thu](docs/04_bao_cao_doanh_thu.png)
### 05 — Cảnh báo tồn kho
![Cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)

## 5. Video demo

**Link video:** [Dán link Google Drive hoặc YouTube sau khi quay video].

Kịch bản demo: mở sơ đồ → chọn bàn trống → mở bàn → thêm món → giảm/xóa món → thanh toán → kiểm tra kho và bàn trống → mở 2 tab thống kê → xuất CSV.

## 6. Kiểm thử trước khi nộp

Xem `KIEM_THU.md` để thực hiện các tình huống và đối chiếu kết quả. Chỉ đánh dấu đạt sau khi chạy thật trên Windows/SQL Server.
