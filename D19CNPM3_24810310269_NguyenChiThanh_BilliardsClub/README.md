# BÀI TẬP 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

## MỤC 1: THÔNG TIN SINH VIÊN
- **Họ và tên sinh viên:** Lê Ngọc Quyền
- **Mã sinh viên:** 24810310259
- **Lớp / Khóa:** D19CNPM3
- **Môn học:** Lập trình C# / Windows Forms (ADO.NET, Disconnected Model, SqlTransaction & Kiến trúc 3-Tier)

---

## MÔ TẢ KIẾN TRÚC & CHỨC NĂNG HỆ THỐNG

### 1. Kiến trúc 3-Tier & Cấu trúc thư mục
- `Database/ScriptDB.sql`: Kịch bản khởi tạo CSDL `BilliardsDB` gồm 4 bảng (`BanBida`, `MenuDichVu`, `HoaDon`, `ChiTietHoaDon`) kèm ràng buộc khóa chính/ngoại, kiểm tra dữ liệu và dữ liệu mẫu (10 bàn Pool/Carom/Snooker, 10 dịch vụ Đồ ăn/Đồ uống/Phụ kiện, hóa đơn lịch sử và bàn đang mở).
- `src/DTO/`: Các lớp đối tượng truyền dữ liệu (`BanBidaDTO`, `MenuDichVuDTO`, `HoaDonDTO`, `ChiTietHoaDonDTO`, `ThongKeDTO`).
- `src/DAL/`: Tầng truy xuất dữ liệu ADO.NET (`DBConnection`, `BanBidaDAL`, `MenuDichVuDAL`, `HoaDonDAL` sử dụng `SqlDataAdapter` + `DataTable` và `SqlTransaction`, `ThongKeDAL`).
- `src/BUS/`: Tầng xử lý nghiệp vụ và kiểm tra ràng buộc (`BanBidaBUS`, `MenuDichVuBUS`, `HoaDonBUS`, `ThongKeBUS`).
- `src/GUI/`: Giao diện WinForms mặc định (`frmMain`, `frmThanhToan`, `frmQuanLyMenu`, `frmStatistics`).

### 2. Chức năng nổi bật
1. **Sơ đồ Bàn Bida trực quan & Đếm giờ thời gian thực (`frmMain`):** Tự động sinh nút bàn trong `FlowLayoutPanel` theo màu trạng thái (`#28A745` Trống, `#DC3545` Đang chơi kèm `Timer` đếm giây trực tiếp, `#6C757D` Bảo trì). Hỗ trợ Mở bàn, Chuyển bàn qua `SqlTransaction` và bật/tắt Bảo trì.
2. **Gọi Đồ uống / Thuê Phụ kiện (Mô hình ngắt kết nối `SqlDataAdapter` + `DataTable`):** Nạp chi tiết hóa đơn qua `SqlDataAdapter`, bind vào `DataGridView` (`AutoGenerateColumns = false`), cộng dồn món trùng, kiểm tra tồn kho trước khi gọi đối với Đồ ăn/Đồ uống, giảm số lượng hoặc hủy món, và đồng bộ `Update()` xuống CSDL.
3. **Tính tiền & Thanh toán (`frmThanhToan` + `SqlTransaction`):** Hỗ trợ tính tiền giờ làm tròn block 15 phút (tối thiểu 15 phút) hoặc chính xác theo phút, nhập giảm giá, sau đó thực hiện giao dịch nguyên tử cập nhật `HoaDon`, trừ `TonKho` trong `MenuDichVu` (bỏ qua nhóm `Phụ kiện`), trả trạng thái `BanBida` về `Trống`, và `Rollback()` an toàn nếu phát sinh lỗi.
4. **Phân hệ Báo cáo & Thống kê (`frmStatistics`):** Lọc theo khoảng ngày & loại bàn; hiển thị 4 KPI, biểu đồ cột chồng & tròn (`WinForms.DataVisualization.Charting.Chart`), bảng doanh thu ngày, hiệu suất từng bàn, Top 5 dịch vụ bán chạy, phân bổ khung giờ (`08h-12h`, `12h-18h`, `18h-24h`), cảnh báo tồn kho (`<= 10`) tô màu đỏ bằng `CellFormatting` và xuất file CSV nhập hàng.

---

## HƯỚNG DẪN CÀI ĐẶT & CHẠY ỨNG DỤNG
1. Đảm bảo SQL Server đang chạy (ví dụ `localhost\QUYEN` hoặc cập nhật chuỗi kết nối `BilliardsDB` trong `src/GUI/App.config`).
2. Chạy script [`Database/ScriptDB.sql`](./Database/ScriptDB.sql) trong SSMS hoặc chạy trực tiếp ứng dụng (lớp `DBConnection` tự động dò instance SQL Server và khởi tạo CSDL nếu chưa tồn tại).
3. Mở [`src/BilliardsClub.sln`](./src/BilliardsClub.sln) bằng Visual Studio hoặc chạy bằng .NET CLI:
   ```powershell
   dotnet run --project src/GUI/GUI.csproj
   ```

## VIDEO CHẠY DEMO
- **Link video demo (Google Drive / YouTube):** `[Đính kèm link video chạy demo tại đây]`

---

## MỤC 2: HÌNH ẢNH KẾT QUẢ CÁC MÀN HÌNH CHỨC NĂNG

### 1. Sơ đồ bàn trực quan (Trống / Đang chơi / Bảo trì & Đếm giờ)
![Sơ đồ bàn trực quan](docs/01_so_do_ban.png)

### 2. Giao diện gọi đồ uống & DataGridView (Disconnected SqlDataAdapter)
![Gọi đồ uống và dịch vụ](docs/02_goi_dich_vu.png)

### 3. Xác nhận thanh toán & tính tiền tự động (SqlTransaction)
![Xác nhận thanh toán](docs/03_thanh_toan.png)

### 4. Báo cáo cơ cấu doanh thu & hiệu suất bàn
![Báo cáo doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 5. Thống kê dịch vụ bán chạy, khung giờ & cảnh báo tồn kho (CSV)
![Thống kê dịch vụ và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)
