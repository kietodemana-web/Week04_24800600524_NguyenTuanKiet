# Quản lý Sinh viên - EF Core (CRUD)

## Cài đặt EF Core (đã có trong .csproj)
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.EntityFrameworkCore.Design

## Chạy Migration (Package Manager Console)
```
Add-Migration InitialCreate   (đã tạo sẵn trong thư mục Migrations)
Update-Database
```
Connection string nằm trong `AppDbContext.cs` (mặc định `(localdb)\MSSQLLocalDB`, DB `QuanLySinhVienDB`).

## Chạy thử (F5)
Thêm / Sửa / Xóa / Tải lại / Lọc SV đạt, sau đó mở SSMS kiểm tra bảng `Students`.
