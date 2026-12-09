# ElectronicStore API

Backend cho website bán đồ điện máy: ASP.NET Core 8 Web API, SQL Server, JWT, thanh toán VNPay và chatbot RAG (Gemini + Qdrant).

## Cấu trúc

Clean Architecture, phụ thuộc chỉ đi vào trong: `Api → Infrastructure → Application → Domain`.

```
ElectronicStore.sln
├── src/
│   ├── ElectronicStore.Domain/          # Entity, enum, hằng số (không phụ thuộc gì)
│   ├── ElectronicStore.Application/     # Use case: abstraction (IAppDbContext, ICurrentUser),
│   │                                    #   Result/Error, pipeline MediatR (logging, validation),
│   │                                    #   Features/<Module>/{Commands,Queries}/<UseCase>/
│   ├── ElectronicStore.Infrastructure/  # EF Core (DbContext, cấu hình, migration), lưu ảnh,
│   │                                    #   settings có validate
│   └── ElectronicStore.Api/             # Controller, DTO, response chung (ApiResponse), JWT, Swagger
├── tests/
│   ├── ElectronicStore.Domain.UnitTests/
│   ├── ElectronicStore.Application.UnitTests/
│   └── ElectronicStore.Api.IntegrationTests/
├── docker-assets/                       # Script khôi phục / sao lưu database
├── docker-compose.yml
└── .env.example                         # Danh sách biến môi trường cần khai báo
```

Mỗi tầng tự đăng ký service qua `AddApplication()`, `AddInfrastructure()`, `AddPresentation()`. Thiếu hoặc sai một mục cấu hình (ví dụ `JwtSettings:SecretKey` ngắn hơn 32 ký tự) thì app dừng ngay khi khởi động, trước khi chạm vào database.

## Cấu hình

Secrets **không** nằm trong `appsettings.json`. Các giá trị trong file đó để trống và được nạp từ biến môi trường hoặc user-secrets.

| Biến môi trường (Docker) | Key cấu hình |
|---|---|
| `SA_PASSWORD` | Mật khẩu SQL Server (dùng để ghép `ConnectionStrings:ElectronicStoreConnection`) |
| `JWT_SECRET_KEY` | `JwtSettings:SecretKey` |
| `MAIL_PASSWORD` | `EmailSettings:Password` (Gmail app password) |
| `GEMINI_API_KEY` | `Gemini:ApiKey` |
| `VNPAY_TMN_CODE` | `VNPay:TmnCode` |
| `VNPAY_HASH_SECRET` | `VNPay:HashSecret` |
| `REDIS_PASSWORD` | Mật khẩu Redis (dùng để ghép `ConnectionStrings:Redis`) |

Các mục không bí mật có giá trị mặc định trong `appsettings.json`, đổi khi deploy nơi khác:

| Key cấu hình | Ý nghĩa |
|---|---|
| `AppSettings:FrontendUrl` | Địa chỉ website, dùng trong link đặt lại mật khẩu gửi qua mail |
| `AppSettings:TimeZone` | Múi giờ của cửa hàng (mặc định `Asia/Ho_Chi_Minh`): ngày đặt đơn, mã đơn theo ngày, khung giờ khuyến mãi và thống kê theo giờ này, không phụ thuộc múi giờ của server |
| `Cors:AllowedOrigins` | Các domain frontend được gọi API từ trình duyệt |
| `ForwardedHeaders:KnownProxies`, `ForwardedHeaders:KnownNetworks` | IP hoặc dải mạng (CIDR) của reverse proxy đứng trước API; chỉ khai báo proxy của mình, nếu không client có thể giả IP. Để trống thì chỉ tin proxy chạy trên cùng máy (loopback) |
| `RateLimiting:*` | Số request mỗi IP cho đăng nhập, quên mật khẩu, chatbot |
| `Outbox:*` | Chu kỳ gửi mail đơn hàng chạy nền và số lần thử lại |
| `Maintenance:*` | Job dọn dẹp hằng ngày: số ngày giữ audit log, mail outbox đã gửi, ảnh của bản ghi đã xoá mềm |
| `ConnectionStrings:Redis` | Redis dùng chung cho cache (và session chatbot) khi chạy nhiều instance. Để trống thì mỗi instance chỉ cache trong RAM của nó; Redis ngắt kết nối chỉ làm `/health` báo `Degraded` |
| `Cache:LocalExpirationSeconds` | Số giây mỗi instance giữ cache trong RAM (mặc định 60). Khi có Redis, thay đổi từ instance khác tới RAM của instance này chậm nhất sau thời gian này |

## Chạy local

Yêu cầu: .NET 8 SDK, SQL Server.

```bash
cd src/ElectronicStore.Api

dotnet user-secrets set "JwtSettings:SecretKey" "<chuỗi ngẫu nhiên, tối thiểu 32 ký tự>"
dotnet user-secrets set "EmailSettings:Password" "<gmail app password>"
dotnet user-secrets set "Gemini:ApiKey" "<gemini api key>"
dotnet user-secrets set "VNPay:TmnCode" "<tmn code>"
dotnet user-secrets set "VNPay:HashSecret" "<hash secret>"

dotnet run
```

Ở môi trường Development, connection string mặc định trỏ tới SQL Server local (`Data Source=.`, Windows Authentication), xem `appsettings.Development.json`. Swagger: http://localhost:5111/swagger

App tự tạo database và chạy migration khi khởi động. Đổi entity (`src/ElectronicStore.Domain`) hoặc cấu hình EF (`src/ElectronicStore.Infrastructure/Persistence/Configurations`) thì tạo migration mới, chạy từ gốc repo (CI sẽ báo lỗi nếu quên):

```bash
dotnet tool restore
dotnet ef migrations add <TenMigration> \
  --project src/ElectronicStore.Infrastructure --startup-project src/ElectronicStore.Api \
  -o Persistence/Migrations
```

## Chạy test

Integration test dựng app thật trên một SQL Server tạm chạy trong Docker (Testcontainers). Cần có Docker và runtime .NET 8.

```bash
dotnet test
```

Test nằm trong `tests/ElectronicStore.Api.IntegrationTests` và ghi lại hành vi hiện tại của API. Xem danh sách bug đã biết trong [docs/refactor-roadmap.md](docs/refactor-roadmap.md).

## Chạy bằng Docker

```bash
cp .env.example .env      # rồi điền giá trị thật
docker compose up -d --build
```

- Khi khởi động, `api` tự chạy EF Core migration nên SQL Server trống cũng có đủ schema. Database khôi phục từ bản sao lưu cũ (chưa có bảng `__EFMigrationsHistory`) được đánh dấu là đã có migration `InitialCreate`.
- Khôi phục dữ liệu từ `docker-assets/restore/data.bak` (không nằm trong git; file khác thì đặt `RESTORE_FILE`) là tuỳ chọn và **xoá database hiện tại**: `docker compose --profile restore run --rm sqlserver-init`, rồi `docker compose restart api`.
- Bản sao lưu nằm ở `docker-assets/backups`, mỗi lần một file có giờ UTC trong tên, không ghi đè file đang dùng để khôi phục. `sqlserver-backup-scheduler` sao lưu định kỳ (`BACKUP_INTERVAL_SECONDS`), `docker compose --profile backup run --rm sqlserver-backup` sao lưu một lần, `uploader-rclone` đẩy bản sao lưu lên Google Drive (cần `rclone.conf`, cũng không nằm trong git).

## Deploy

Push lên branch `production` sẽ kích hoạt GitHub Actions (`.github/workflows/deploy.yml`): SSH vào VPS, `git pull` rồi `docker compose up -d --build --no-deps api`.

`.env` và `rclone.conf` phải có sẵn trên VPS; `docker-assets/restore/data.bak` chỉ cần khi khôi phục.
