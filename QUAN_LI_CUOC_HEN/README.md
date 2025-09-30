# Ứng dụng Quản lý Cuộc hẹn Bệnh viện

## Mô tả
Ứng dụng WinForm quản lý cuộc hẹn giữa bệnh nhân và bác sĩ với giao diện hiện đại sử dụng Guna UI2.

## Tính năng chính

### 1. Thêm cuộc hẹn (Add Appointment)
- Nhập thông tin bác sĩ (ID, tên)
- Nhập thông tin bệnh nhân (ID, tên)
- Chọn thời gian bắt đầu và kết thúc
- Kiểm tra xung đột thời gian với bác sĩ
- Hiển thị danh sách cuộc hẹn hiện có

### 2. Chỉnh sửa cuộc hẹn (Edit Appointment)
- Chọn cuộc hẹn từ danh sách
- Cập nhật thông tin cuộc hẹn
- Thay đổi trạng thái (Scheduled, Completed, Cancelled)
- Thêm ghi chú

### 3. Tìm kiếm cuộc hẹn (Search Appointment)
- Tìm kiếm theo từ khóa chung
- Tìm kiếm theo tên bác sĩ
- Tìm kiếm theo tên bệnh nhân
- Hiển thị kết quả tìm kiếm

### 4. Xem tất cả cuộc hẹn (Show All Appointment)
- Hiển thị tất cả cuộc hẹn
- Lọc theo trạng thái
- Lọc theo ngày
- Đếm số lượng cuộc hẹn

### 5. Xóa cuộc hẹn (Remove Appointment)
- Chọn cuộc hẹn cần xóa
- Xác nhận trước khi xóa
- Tìm kiếm cuộc hẹn trước khi xóa

## Cấu trúc dự án

```
QUANLICUOCHEN/
├── Models/
│   ├── Doctor.cs          # Model bác sĩ
│   ├── Patient.cs         # Model bệnh nhân
│   └── Appointment.cs     # Model cuộc hẹn
├── Managers/
│   └── AppointmentManager.cs  # Quản lý dữ liệu
├── All User Control/
│   ├── UC_AddAppointment.cs
│   ├── UC_EditAppointment.cs
│   ├── UC_SearchAppointment.cs
│   ├── UC_ShowAllAppointment.cs
│   └── UC_RemoveAppointment.cs
├── Form1.cs               # Form chính
└── Program.cs             # Entry point
```

## Cách sử dụng

### Thêm cuộc hẹn mới:
1. Click vào "Add Appointment"
2. Nhập thông tin bác sĩ (ID và tên)
3. Nhập thông tin bệnh nhân (ID và tên)
4. Nhập thời gian bắt đầu và kết thúc (định dạng: yyyy-MM-dd HH:mm)
5. Click "Add Appointment"

### Chỉnh sửa cuộc hẹn:
1. Click vào "Edit Appointment"
2. Chọn cuộc hẹn từ danh sách
3. Chỉnh sửa thông tin cần thiết
4. Click "Cập nhật"

### Tìm kiếm:
1. Click vào "Search Appointment"
2. Nhập từ khóa tìm kiếm hoặc tên bác sĩ/bệnh nhân
3. Click nút tìm kiếm tương ứng

### Xóa cuộc hẹn:
1. Click vào "Remove Appointment"
2. Chọn cuộc hẹn cần xóa
3. Click "Xóa" và xác nhận

## Dữ liệu mẫu

Ứng dụng đã có sẵn dữ liệu mẫu:

### Bác sĩ:
- BS. Nguyễn Văn An (Tim mạch)
- BS. Trần Thị Bình (Nhi khoa)
- BS. Lê Văn Cường (Ngoại khoa)
- BS. Phạm Thị Dung (Sản phụ khoa)

### Bệnh nhân:
- Nguyễn Thị Lan (35 tuổi, Nữ)
- Trần Văn Minh (28 tuổi, Nam)
- Lê Thị Hoa (45 tuổi, Nữ)
- Phạm Văn Đức (52 tuổi, Nam)

### Cuộc hẹn mẫu:
- APT001: BS. Nguyễn Văn An với Nguyễn Thị Lan (15/01/2024)
- APT002: BS. Trần Thị Bình với Trần Văn Minh (16/01/2024)

## Yêu cầu hệ thống
- Windows 10/11
- .NET Framework 4.7.2 hoặc cao hơn
- Guna UI2 WinForms

## Lưu ý
- Thời gian phải được nhập theo định dạng: yyyy-MM-dd HH:mm
- Không thể đặt cuộc hẹn trong quá khứ
- Không thể đặt cuộc hẹn trùng thời gian với cùng một bác sĩ
- Thời gian kết thúc phải sau thời gian bắt đầu
