# ElectronicStore API

Backend cho website bán đồ điện máy: ASP.NET Core 8 Web API, SQL Server, JWT, thanh toán VNPay và chatbot RAG (Gemini + Qdrant).

## Cấu trúc

```
ElectronicStore.Api/
├── ElectronicStore.Api.sln
└── ElectronicStore.Api/
    ├── Controllers/        # API endpoints
    ├── Data/               # Entity + DbContext (EF Core)
    ├── Dto/                # Request/response models
    ├── Service/            # Token, email, vector search
    ├── Services/           # Chatbot (Gemini, Qdrant, RAG)
    ├── Helper/             # VNPay, ảnh, session
    ├── docker-assets/      # Script khôi phục / sao lưu database
    ├── docker-compose.yml
    └── .env.example        # Danh sách biến môi trường cần khai báo
```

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
- Khôi phục dữ liệu từ `docker-assets/data.bak` (không nằm trong git) là tuỳ chọn và **xoá database hiện tại**: `docker compose --profile restore run --rm sqlserver-init`, rồi `docker compose restart api`.
- `sqlserver-backup-scheduler` sao lưu định kỳ, `uploader-rclone` đẩy bản sao lưu lên Google Drive (cần `rclone.conf`, cũng không nằm trong git).

## Deploy

Push lên branch `production` sẽ kích hoạt GitHub Actions (`.github/workflows/deploy.yml`): SSH vào VPS, `git pull` rồi `docker compose up -d --build --no-deps api`.

`.env`, `rclone.conf` và `docker-assets/data.bak` phải có sẵn trên VPS.
