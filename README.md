# RentMate Mobile (CMP177)

## Hướng dẫn chạy project sau khi clone/pull
1. Copy `Project.Api/appsettings.example.json` thành `Project.Api/appsettings.json` (đổi `Server=.` thành `Server=.\SQLEXPRESS` nếu máy dùng SQL Express).
2. Tạo database bằng EF Core:
   dotnet ef database update --project Project.Data --startup-project Project.Api
3. Chạy Backend API (Terminal 1):
   dotnet run --project Project.Api
4. Chạy Flutter App trên máy ảo Android (Terminal 2):
   cd mobile_app
   flutter pub get
   flutter run