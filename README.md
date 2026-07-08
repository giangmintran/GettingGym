# GettingGym - Hướng dẫn chạy Migration

## Môi trường
- .NET SDK đã cài đặt
- SQL Server đang chạy và có thể truy cập
- Project đang sử dụng EF Core với SQL Server

## Cài đặt EF Core CLI (nếu chưa có)
Chạy lệnh sau:

```powershell
dotnet tool install --global dotnet-ef
```

## Tạo Migration
Từ thư mục gốc của solution:

```powershell
dotnet ef migrations add <TenMigration> --project src/GettingGym.Infrastructure --startup-project src/GettingGym.Api
```

Ví dụ:

```powershell
dotnet ef migrations add InitialCreate --project src/GettingGym.Infrastructure --startup-project src/GettingGym.Api
```

## Cập nhật Database
Sau khi tạo migration, chạy:

```powershell
dotnet ef database update --project src/GettingGym.Infrastructure --startup-project src/GettingGym.Api
```

## Lưu ý
- Đảm bảo connection string trong file appsettings.json hoặc appsettings.Development.json đúng.
- Nếu dùng SQL Server LocalDB/SQL Server Express, hãy chắc chắn instance đang chạy.
- Sau khi thay đổi model, hãy tạo migration mới trước khi update database.
