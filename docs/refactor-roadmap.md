# Lộ trình refactor sang Clean Architecture

Mục tiêu: chuyển ElectronicStore API sang Clean Architecture, có xoá mềm và audit log, đạt chuẩn dự án thực tế, **giữ nguyên nghiệp vụ và API contract**.

## Tiến độ

- [ ] Phase 0: Chuẩn bị (CI, quy ước code). CI và `.editorconfig` đã xong, còn bật branch protection trên GitHub
- [x] Phase 1: Lưới an toàn: 83 integration test trong `tests/ElectronicStore.Api.IntegrationTests`
- [x] Phase 2: Code-first + enum: migration `InitialCreate`, enum cho trạng thái, 95 test
- [x] Phase 3: Dựng khung solution 4 layer: Domain, Application, Infrastructure, Api trong `src/`
- [x] Phase 4: Xoá mềm + audit log: 9 bảng xoá mềm, bảng `AuditLogs`, API thùng rác và lịch sử thay đổi cho Admin, 129 test
- [x] Phase 5: Chuyển từng module. Xong cả 11 module (Brand, Category, Banner, Supplier, Product, Auth, Customer, Employee, ProductReview, QuestionAndAnswer, Voucher, FlashSale, Cart, Import, Order, Checkout, Statistics, Chatbot), 312 test
- [x] Phase 6: Domain event + Outbox: mail đơn hàng đi qua bảng `OutboxMessages`, xử lý nền có thử lại, 320 test
- [x] Phase 7: Hardening cho production

## Hiện trạng (12/2026)

- 21 controller (khoảng 5.400 dòng), 19 controller dùng thẳng `DbContext`. Logic nghiệp vụ nằm trong controller.
- Database-first: entity scaffold từ DB, không có migration, schema chỉ tồn tại trong file `.bak`.
- Không có enum: khoảng 36 chuỗi trạng thái gõ tay (`"Delivered"`, `"Pending"`, `"UnPaid"`, `"percent"`, `"COD"`…).
- 22 chỗ xoá cứng. `IsActive` được dùng lẫn cho cả nghĩa "ẩn" và "xoá".
- Trả về tuple `(bool Success, string Message, object? Data)` và có 114 chỗ `catch (Exception)`.
- `DateTime.Now` ở khắp nơi, múi giờ Việt Nam được xử lý bằng cách đặt `TZ` trong Dockerfile.
- Không có test.

## Nguyên tắc

1. **Giữ nguyên nghiệp vụ và API contract.** Route, request và response giữ nguyên. Viết test ghi lại hành vi hiện tại trước khi sửa code.
2. **Chuyển dần từng phần (strangler), không viết lại từ đầu.** Mỗi lần một module, mỗi module một PR. Sau mỗi commit app vẫn build được, vẫn chạy được, test vẫn pass.
3. **Thực dụng.** Không tự viết generic Repository/UnitOfWork bọc EF Core (`DbContext` vốn đã là Unit of Work). Không dùng CQRS với hai database riêng. Không chia microservice.

## Kiến trúc đích

```
src/
├── ElectronicStore.Domain/          # Không phụ thuộc gì
│   ├── Common/        Entity, AggregateRoot, IAuditable, ISoftDeletable, IDomainEvent
│   ├── Enums/         OrderStatus, PaymentStatus, PaymentMethod, DiscountType, ImportStatus
│   ├── Catalog/       Product, ProductImage, Category, Brand
│   ├── Ordering/      Order, OrderDetail, Payment, Voucher, FlashSale…
│   ├── Customers/  Inventory/  Identity/
│   └── Exceptions/    DomainException
├── ElectronicStore.Application/     # Use case: chỉ phụ thuộc Domain
│   ├── Common/        Result<T>, PagedList, ValidationBehavior, TransactionBehavior
│   ├── Abstractions/  IAppDbContext, ICurrentUser, IDateTimeProvider, IEmailSender,
│   │                  IPaymentGateway, IFileStorage, IChatModel, IVectorStore
│   └── Features/      Products/Commands/CreateProduct/{Command, Handler, Validator}
│                      Products/Queries/GetProducts/…
├── ElectronicStore.Infrastructure/  # EF Core, VNPay, SMTP, Gemini, Qdrant, JWT, BCrypt
│   ├── Persistence/   AppDbContext, Configurations/, Migrations/, Interceptors/
│   ├── Outbox/        OutboxMessage, OutboxProcessor (BackgroundService)
│   └── Services/
└── ElectronicStore.Api/             # Controller mỏng, auth, exception handler, Swagger
tests/
├── Domain.UnitTests/  Application.UnitTests/
└── Api.IntegrationTests/            # WebApplicationFactory + Testcontainers (SQL Server)
```

- **Truy cập dữ liệu:** Application dùng `IAppDbContext` (expose `DbSet`), Infrastructure implement.
- **Thư viện:** MediatR, FluentValidation, Serilog, Testcontainers. Mapping viết tay hoặc dùng Mapster.

---

## Phase 0: Chuẩn bị (1–2 ngày)

- CI chạy `build` + `test` cho mọi PR vào `develop` và `production`.
- Bật branch protection cho `production` và `develop` (bắt buộc qua PR, CI phải xanh). Cài đặt trên GitHub.
- Thêm `.editorconfig`.

**Xong khi:** PR mở ra thì CI tự chạy.

## Phase 1: Lưới an toàn (4–5 ngày)

Dựng DB test bằng Testcontainers (SQL Server) có seed dữ liệu. Viết integration test ghi lại **hành vi hiện tại** (kể cả chỗ hơi lạ) cho các luồng:

| Luồng | Điểm cần kiểm tra |
|---|---|
| Auth | Đăng nhập, refresh token, quên mật khẩu, phân quyền theo role |
| Product | Lọc, phân trang, chi tiết, giá flash sale |
| Cart | Thêm, sửa, xoá |
| Checkout COD | Trừ kho, trừ điểm, áp voucher, xoá giỏ hàng |
| Checkout VNPay | Tạo URL, callback đúng/sai chữ ký, không xử lý đơn hai lần |
| Order | Chuyển trạng thái, huỷ, hoàn tiền |
| Import | Nhập hàng làm tăng tồn kho |
| Statistics | Doanh thu, chi phí theo ngày, tháng, năm |

**Xong khi:** khoảng 40–60 test xanh trên code hiện tại.

### Bug phát hiện trong Phase 1

Các test dưới đây ghi lại **hành vi hiện tại, kể cả khi sai**. Khi sửa một bug, sửa luôn test tương ứng trong cùng PR và ghi rõ trong mô tả PR.

| # | Bug | Mức độ | Test |
|---|---|---|---|
| 1 | ~~Endpoint quản trị không cần đăng nhập: CRUD Supplier, tạo Employee, xoá FlashSale và FlashSaleItem, hoàn tiền đơn (`Order/Refund`), AdminController (Qdrant)~~ (đã sửa ở Phase 5) | Cao | `KnowledgeBaseTests.Knowledge_base_endpoints_are_for_admins_only`, `OrderTests.Refund_…` |
| 2 | ~~Chi tiết và danh sách sản phẩm trả về `CostPrice` (giá vốn) cho khách không đăng nhập~~ (đã sửa ở Phase 5) | Cao | `ProductTests.Cost_price_is_shown_to_staff_only` |
| 3 | ~~Callback VNPay không idempotent: gọi lại thì tạo thêm Payment~~ (đã sửa ở Phase 5) | Cao | `VnPayTests.Repeated_callback_records_one_payment_and_one_email` |
| 4 | ~~Quy đổi điểm không thống nhất: COD 1 điểm = 10.000đ, VNPay 1 điểm = 1.000đ~~ (đã sửa ở Phase 5) | Trung bình | `CheckoutCodTests`, `VnPayTests` |
| 5 | ~~VNPay dùng điểm mà không dùng voucher: điểm bị trừ nhưng tổng tiền không giảm~~ (đã sửa ở Phase 5) | Trung bình | `VnPayTests.Points_without_voucher_are_discounted_at_10000_each` |
| 6 | ~~Thanh toán VNPay thất bại: đơn chuyển `UnPaid` nhưng không hoàn lại tồn kho~~ (đã sửa ở Phase 5) | Trung bình | `VnPayTests.Failed_payment_marks_order_unpaid_and_gives_back_stock_points_and_voucher` |
| 7 | ~~Huỷ đơn không hoàn lại điểm đã dùng~~ (đã sửa ở Phase 5) | Trung bình | `OrderTests.Cancelling_gives_back_used_points` |
| 8 | ~~Đơn VNPay giao thành công không được cộng điểm (chỉ COD được cộng)~~ (đã sửa ở Phase 5) | Trung bình | `OrderTests.Delivering_vnpay_order_awards_points_too` |
| 9 | ~~Checkout không bao giờ trừ số lượng voucher~~ (đã sửa ở Phase 5) | Trung bình | `CheckoutCodTests.Amount_voucher_is_subtracted_and_one_voucher_is_used_up` |
| 10 | ~~Danh sách sản phẩm trả 500 nếu có sản phẩm không có nhà cung cấp~~ (đã sửa ở Phase 5) | Trung bình | `ProductTests.GetAll_lists_a_product_without_supplier` |
| 11 | ~~Checkout không đăng nhập không gửi mail xác nhận, kể cả khi số điện thoại thuộc khách có tài khoản~~ (đã sửa ở Phase 5) | Thấp | `GuestCheckoutTests.Guest_order_reuses_…` |
| 12 | ~~Đăng ký bằng số điện thoại của khách vãng lai tạo ra 2 bản ghi Customer~~ (đã sửa ở Phase 5) | Thấp | `AuthTests.Register_with_guest_phone_links_the_guest_record` |
| 13 | ~~Thêm vào giỏ không kiểm tra sản phẩm đã ẩn (`IsActive = false`)~~ (đã sửa ở Phase 5) | Thấp | `CartTests.Add_hidden_product_returns_400` |
| 14 | ~~Checkout COD gửi mail sau khi commit; nếu SMTP lỗi thì trả 500 dù đơn đã tạo~~ (đã sửa ở Phase 5) | Thấp | `OutboxTests.A_mail_that_fails_is_retried_on_the_next_run` |
| 15 | ~~Tạo nhân viên đặt mật khẩu mặc định bằng chính username~~ (đã sửa ở Phase 5) | Cao | `EmployeeTests.Admin_creates_an_employee_who_gets_a_random_password_by_email` |

### Chạy test

Cần Docker và runtime .NET 8 (SDK mới hơn vẫn build được, nhưng test host phải chạy trên .NET 8):

```bash
dotnet test
```

## Phase 2: Code-first + enum (2–3 ngày)

- Chuyển cấu hình từ `OnModelCreating` sang `IEntityTypeConfiguration<T>`, mỗi entity một file.
- Tạo migration `InitialCreate` khớp schema hiện tại, đánh dấu đã áp dụng cho DB đang có (không chạy lại). Không mất dữ liệu.
- Thêm enum, map bằng `HasConversion<string>()`. Database vẫn lưu chuỗi như cũ:
  - `OrderStatus`: Pending, Processing, Shipping, Delivered, Cancelled, UnPaid
  - `PaymentStatus`: UnPaid, Paid, Refunded
  - `PaymentMethod`: COD, VNPay
  - `DiscountType`: Percent, Amount
  - `ImportStatus`
  - `RoleName`: thay chuỗi `"Admin,Employee"` trong các `[Authorize]`

**Xong khi:** DB dựng được từ migration (không cần `.bak`), không còn chuỗi trạng thái gõ tay, test Phase 1 vẫn xanh.

### Kết quả

- `Data/Configurations/`: 24 file cấu hình. Script tạo schema từ model mới giống hệt từng dòng với model scaffold cũ.
- `Data/Migrations/`: migration `InitialCreate`, seed 3 role với Id cố định 1, 2, 3 (`Accounts.RoleID` mặc định là 3).
- App tự chạy migration khi khởi động (`DatabaseMigrator`). Database đã có bảng nhưng chưa có `__EFMigrationsHistory` (khôi phục từ `.bak` cũ) thì được đánh dấu đã có `InitialCreate` rồi mới migrate tiếp.
- CI chạy `dotnet ef migrations has-pending-model-changes`: sửa entity mà quên tạo migration thì CI đỏ.
- Docker: `api` chờ SQL Server healthy; khôi phục từ `.bak` chuyển sang profile `restore`, chỉ chạy khi gọi rõ.
- Enum nằm trong `Data/Enums/`. Database và JSON giữ nguyên chuỗi cũ: enum được gắn `JsonStringEnumConverter`, riêng `DiscountType` lưu và trả về chữ thường (`percent`, `amount`).
- Role dùng hằng số `RoleNames` (`Admin`, `Employee`, `Customer`, `Staff` = `"Admin,Employee"`), vì `[Authorize]` cần hằng số lúc compile.
- Thêm `StatusFieldContractTests` chốt chuỗi trạng thái trong request, response và database. Tổng 95 test.

**Thay đổi hành vi (có chủ ý):** tạo hoặc sửa voucher với `discountType` không phải `percent`/`amount` giờ trả 400. Trước đây giá trị lạ vẫn được lưu và voucher đó không bao giờ giảm giá.

**Trước khi chạy trên database thật:** giá trị nằm ngoài enum sẽ làm lỗi khi đọc bản ghi. Kiểm tra trước bằng:

```sql
SELECT 'Orders.Status', Status FROM Orders WHERE Status NOT IN ('Pending','Processing','Shipping','Delivered','Cancelled','UnPaid')
UNION ALL SELECT 'Orders.PaymentMethod', PaymentMethod FROM Orders WHERE PaymentMethod NOT IN ('COD','VNPay')
UNION ALL SELECT 'Payments.Status', Status FROM Payments WHERE Status NOT IN ('UnPaid','Paid','Refunded')
UNION ALL SELECT 'Payments.Method', Method FROM Payments WHERE Method NOT IN ('COD','VNPay')
UNION ALL SELECT 'Imports.Status', Status FROM Imports WHERE Status NOT IN ('Pending','Delivered','Cancelled')
UNION ALL SELECT 'Imports.PaymentStatus', PaymentStatus FROM Imports WHERE PaymentStatus NOT IN ('UnPaid','Paid')
UNION ALL SELECT 'Voucher.DiscountType', DiscountType FROM Voucher WHERE DiscountType NOT IN ('percent','amount')
```

Kết quả phải rỗng (đã kiểm chứng: EF báo lỗi `Cannot convert string value ... to any value in the mapped enum`). Sai chữ hoa thường như `delivered` thì vẫn đọc được và được ghi lại đúng chuẩn ở lần lưu sau.

## Phase 3: Dựng khung solution (2–3 ngày)

- Tạo 4 project, chuyển entity sang `Domain`, `DbContext` sang `Infrastructure`. Controller cũ tạm thời vẫn gọi thẳng `DbContext`.
- Dời `Dockerfile` ra gốc repo (build context = gốc repo), rồi thêm `Directory.Build.props` cho các thiết lập chung (Nullable, analyzers…).
- Building blocks:
  - `Result<T>`: thay tuple `(bool, string, object?)`.
  - Exception handler toàn cục trả về `ProblemDetails`: bỏ các `catch (Exception)`.
  - Pipeline MediatR: `ValidationBehavior`, `LoggingBehavior`, `TransactionBehavior`.
  - `ICurrentUser`: thay `int.Parse(User.FindFirst("AccountID").Value)`.
  - `IDateTimeProvider`: thay `DateTime.Now`.
  - Options pattern có `ValidateOnStart`.

**Xong khi:** solution có 4 layer, app chạy như cũ, test xanh.

### Kết quả

- `src/` có 4 project, phụ thuộc một chiều `Api → Infrastructure → Application → Domain`. Mỗi tầng tự đăng ký service: `AddApplication()`, `AddInfrastructure()`, `AddPresentation()`.
- Application: `IAppDbContext`, `ICurrentUser`, `Result`/`Error`, pipeline MediatR (logging, validation). MediatR giữ bản 12.4.1 vì từ bản 13 phải mua license.
- Dùng `TimeProvider` có sẵn của .NET thay cho `IDateTimeProvider` tự viết. `TransactionBehavior` để sang Phase 5, khi có handler đầu tiên cần nó.
- Mọi mục cấu hình là options có validate, app dừng ngay khi khởi động nếu thiếu hoặc sai.
- Lỗi không bắt được trả về 500 `ProblemDetails` kèm `traceId`, không lộ chi tiết. Các `catch (Exception)` cũ vẫn trả `ex.Message`, sẽ bỏ dần theo từng module ở Phase 5.

## Phase 4: Xoá mềm + audit log (3–4 ngày)

### Xoá mềm

```csharp
public interface ISoftDeletable
{
    bool IsDeleted { get; }
    DateTime? DeletedAt { get; }
    int? DeletedBy { get; }
}
```

- `SoftDeleteInterceptor`: entity ở trạng thái `Deleted` được đổi thành `Modified` và gán `IsDeleted`, `DeletedAt`, `DeletedBy`. Code nghiệp vụ vẫn gọi `Remove()`.
- Query filter toàn cục `HasQueryFilter(e => !e.IsDeleted)` cho mọi `ISoftDeletable`. Admin xem thùng rác bằng `IgnoreQueryFilters()`.
- Unique index có filter `[IsDeleted] = 0` cho Email, Phone, VoucherCode, tên Brand/Category.
- Không tự xoá dây chuyền: chỉ định rõ (ví dụ xoá Product thì xoá mềm ProductImage). Product đã xoá vẫn hiển thị đúng trong đơn hàng cũ.
- Có API khôi phục (Restore) cho Admin.
- `IsActive` (ẩn/hiện theo nghiệp vụ) giữ nguyên, tách khỏi `IsDeleted`.

| Xoá mềm | Không bao giờ xoá (dùng trạng thái) | Xoá cứng |
|---|---|---|
| Product, Category, Brand, Supplier, Voucher, Banner, FlashSale, Customer, Employee, Account, ProductReview, QuestionAndAnswer | Order, OrderDetail, Payment, Import, ImportDetail | Cart, AccountToken, FavoriteProduct |

### Audit log

**Tầng 1: cột audit trên entity.** `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` qua `IAuditable`, gán tự động bằng `AuditableInterceptor`.

**Tầng 2: bảng `AuditLogs`.**

```
Id, UserId, UserName, Action (Create/Update/SoftDelete/Restore/Delete),
EntityName, EntityId, OldValues (json), NewValues (json), ChangedColumns,
TimestampUtc, IpAddress, TraceId
```

- `AuditLogInterceptor` đọc `ChangeTracker` trước `SaveChanges`. Với bản ghi mới thêm, lấy Id sau khi lưu.
- Không ghi field nhạy cảm (`PasswordHash`, token, OTP), đánh dấu bằng `[AuditIgnore]`.
- Index `(EntityName, EntityId)` và `TimestampUtc`. Có API cho Admin xem lịch sử thay đổi của một bản ghi.

**Lịch sử nghiệp vụ tách riêng:**
- `OrderStatusHistory`: ai đổi trạng thái đơn, lúc nào, lý do gì.
- `SecurityLog`: đăng nhập thành công/thất bại, đổi mật khẩu.

**Xong khi:** xoá bất kỳ bản ghi nào đều là xoá mềm, mọi thay đổi đều có log, test xanh.

### Kết quả

- **Xoá mềm** cho 9 bảng đang có API xoá: Product, Category, Brand, Supplier, Voucher, Banner, FlashSale, ProductReview, QuestionAndAnswer. Entity kế thừa `SoftDeletableEntity`; `SoftDeleteInterceptor` đổi `Remove()` thành cập nhật `IsDeleted`, `DeletedAt`, `DeletedBy`; query filter ẩn bản ghi đã xoá.
- Customer, Employee, Account chưa có API xoá nên chỉ có cột audit. Thêm xoá mềm khi làm module Account (Phase 5).
- Bản ghi con đi theo bản ghi cha: ảnh của Product và item của FlashSale được giữ nguyên (FlashSaleItem có filter theo FlashSale), file ảnh trên đĩa cũng giữ để còn khôi phục.
- `VoucherCode` vẫn unique trên cả voucher đã xoá: đơn hàng tham chiếu voucher bằng mã, dùng lại mã sẽ làm lịch sử lẫn lộn.
- **Audit:** `CreatedAt/By`, `UpdatedAt/By` trên 15 bảng (`AuditableEntityInterceptor`). Bản ghi cũ có `CreatedAt` = thời điểm chạy migration, riêng Orders, Imports, Payments lấy theo ngày nghiệp vụ.
- **Bảng `AuditLogs`** (`AuditLogInterceptor`): ghi trong cùng transaction với thay đổi, nên không có thay đổi nào thiếu log. Update chỉ ghi các cột thực sự đổi. `[AuditIgnore]` loại `PasswordHash` và cả bảng `AccountToken`, `Cart`, `FavoriteProduct`. Không lưu username (join từ Accounts khi đọc).
- **API cho Admin:** `GET api/audit-logs?entityName=&entityId=&userId=&page=&pageSize=`, `GET api/recycle-bin`, `GET api/recycle-bin/{bin}`, `POST api/recycle-bin/{bin}/{id}/restore`. Khôi phục Product khi Category/Brand/Supplier của nó còn bị xoá thì trả 409. Các endpoint mới trả lỗi dạng `ProblemDetails` có `code`.
- `OrderStatusHistory` và `SecurityLog` chuyển sang Phase 5 (module Order và Auth), vì cần sửa chính các luồng đó.

**Thay đổi hành vi (có chủ ý):** xoá Supplier đang có sản phẩm giờ trả 400 (trước đây khoá ngoại chặn và trả 500). Lịch sử nhập hàng vẫn hiện nhà cung cấp đã xoá.

**Lưu ý cho Phase 5:** handler phải load entity có tracking trước khi sửa (`Update()` trên object không được track thì không có giá trị cũ để ghi log), và chỉ load đúng entity cần xoá (EF áp quy tắc xoá cho các entity con đang được track ngay lúc gọi `Remove()`).

## Phase 5: Chuyển từng module (3–4 tuần, mỗi module một PR)

| # | Module | Ghi chú |
|---|---|---|
| 1 ✅ | Brand, Category, Banner, Supplier | CRUD đơn giản, chốt cách làm chung |
| 2 ✅ | Product + ProductImage | Dùng `IImageStorage` đã có từ module 1 |
| 3 ✅ | Account/Auth, Customer, Employee | JWT, BCrypt nằm sau interface |
| 4 ✅ | ProductReview, QuestionAndAnswer | |
| 5 ✅ | Voucher, FlashSale | Quy tắc giảm giá nằm trong Domain |
| 6 ✅ | Cart | |
| 7 ✅ | Import | Tăng tồn kho |
| 8 ✅ | Order | State machine: `order.Ship()`, `order.Cancel()` tự kiểm tra trạng thái hợp lệ |
| 9 ✅ | Checkout + VNPay | `IPaymentGateway`, callback idempotent |
| 10 ✅ | Statistics | Query chỉ đọc, `AsNoTracking` + projection |
| 11 ✅ | Chatbot | Gemini, Qdrant sau `IChatModel`, `IVectorStore` |

**Mỗi PR xong khi:** controller chỉ gọi MediatR, có validator, test Phase 1 vẫn xanh, thêm unit test cho Domain, route không đổi.

### Cách làm chung (chốt ở module 1)

- Mỗi use case một thư mục `Application/Features/<Module>/{Commands|Queries}/<UseCase>/`, mỗi type một file: `<UseCase>Command` (hoặc `Query`), `...Validator`, `...Handler`. Namespace theo thư mục. Phần dùng chung của module (`<Module>Errors`, response, mapping, rule) nằm ở gốc `Features/<Module>/`.
- Entity không còn setter public: tạo bằng `Create(...)`, sửa bằng method (`Update`, `Rename`, `ChangeImage`), giá trị rỗng bị chặn ngay trong Domain.
- Ảnh đi qua `IImageStorage` (`LocalImageStorage` ghi vào `wwwroot`). Tên file là GUID nên không trùng, không lấy tên do người dùng gửi, trình duyệt không bị cache ảnh cũ. Ảnh được kiểm tra cả đuôi file lẫn chữ ký nhị phân (JPEG, PNG, GIF, WebP) và tối đa 10 MB. File mới bị xoá nếu lưu DB lỗi; file cũ chỉ bị xoá sau khi lưu DB thành công.
- Controller kế thừa `ApiController`, chỉ gửi request qua `ISender`. Endpoint cũ trả chuỗi thông báo vẫn trả đúng chuỗi đó.

### Kết quả module 1

- Route và body khi thành công giữ nguyên, trừ các thay đổi dưới đây.
- **Thay đổi hành vi (có chủ ý):**
  - Lỗi trả về dạng `ProblemDetails` có `code` (ví dụ `Brand.NotFound`). Lỗi dữ liệu đầu vào trả `ValidationProblemDetails` liệt kê từng trường.
  - Thêm, sửa, xoá Supplier cần đăng nhập Staff (sửa bug #1 phần Supplier). Xem Supplier vẫn công khai vì trang sản phẩm đang lọc theo nhà cung cấp.
  - Supplier trả về đúng 4 trường (`supplierId`, `supplierName`, `supplierPhone`, `supplierAddress`), không còn trả cả entity. Số điện thoại chỉ nhận chữ số, tối đa 10 ký tự.
  - Thêm và sửa Banner trả `imageUrl` là URL đầy đủ, giống API danh sách (trước đây trả nguyên entity với tên file).
- **Bug đã sửa thêm:**
  - Tìm Category trả link ảnh trỏ vào thư mục Brand.
  - Sửa ảnh Banner lưu file mới nhưng không cập nhật `ImageUrl`, nên vẫn hiện ảnh cũ.
  - Tên file ảnh Banner lấy từ tên banner do người dùng nhập; hai banner trùng tên ghi đè ảnh của nhau.
  - Upload chỉ kiểm tra đuôi file, nên file script đổi đuôi `.png` vẫn được lưu.
  - Thêm Brand/Category lưu DB hai lần; nếu ghi ảnh lỗi thì còn bản ghi không có ảnh.

### Kết quả module 2 (Product)

- Danh sách và chi tiết sản phẩm đọc bằng một projection: giá flash sale, điểm đánh giá, số đã bán, ảnh, review và câu trả lời đều nằm trong vài query cố định mỗi trang (trước đây mỗi sản phẩm 4 query, mỗi review thêm 1 query).
- Ảnh sản phẩm thuộc về Product: `ChangeMainImage`, `ReplaceSubImages`. File được lưu và dọn qua `ImageChangeSet`, dùng chung với module 1.
- `SellPrice` và `StockQuantity` của Product còn setter public vì Cart, Checkout, Import, Order đang sửa trực tiếp; sẽ khoá lại khi chuyển các module đó.
- **Thay đổi hành vi (có chủ ý):**
  - `costPrice` chỉ trả cho Staff (sửa bug #2). Khách không còn thấy trường này.
  - Danh sách có thêm `amountReview`, chi tiết có thêm `supplierId`, để hai API trả cùng một dạng.
  - Phân trang giới hạn `pageNumber ≥ 1`, `pageSize` 1–100; tìm kiếm cần từ khoá.
  - Mô tả phải có ít nhất một dòng `Tên: Giá trị`; category, brand, supplier không tồn tại trả 400 có `code`. Trước đây cả hai trường hợp đều trả 500.
  - Ảnh phụ không còn bắt buộc khi thêm sản phẩm. Ảnh không hợp lệ khi sửa trả 400 (trước đây ảnh chính sai bị bỏ qua, ảnh phụ sai vẫn được lưu).
- **Bug đã sửa thêm:**
  - Điểm đánh giá trung bình tính cả câu trả lời của nhân viên (câu trả lời copy số sao của review gốc), nên review được trả lời bị tính hai lần.
  - `replyReview.createAt` luôn là `0001-01-01`.
  - Sửa ảnh chính của sản phẩm chưa có ảnh chính trả 500.
  - Sửa sản phẩm xoá file ảnh cũ trước khi lưu DB; DB lỗi thì mất ảnh.
- **Còn để lại:** review trong trang sản phẩm vẫn trả số điện thoại người đánh giá cho mọi người xem; xử lý ở module 4.

### Kết quả module 3 (Auth, Customer, Employee)

- BCrypt, JWT và SMTP nằm sau `IPasswordHasher`, `ITokenProvider`, `IEmailService` trong Application; bản cài đặt ở Infrastructure. `TokenService`, `EmailService` và `ImageHelper` trong Api đã xoá.
- Account, AccountToken, Customer, Employee chỉ đổi qua factory và method (`Account.Create`, `Customer.Register`, `Customer.LinkAccount`, `Employee.Hire`...). `Customer.Point` còn setter public vì Checkout và Order đang cộng trừ điểm trực tiếp.
- Đăng ký chạy trong một `SaveChanges` thay vì ba lần, không còn tài khoản dở dang khi lỗi giữa chừng.
- **Thay đổi hành vi (có chủ ý):**
  - Refresh token chỉ lưu dạng SHA-256 trong DB; lộ bảng `AccountTokens` không dùng lại được token. Token cũ đã cấp trước khi deploy sẽ không refresh được, người dùng phải đăng nhập lại một lần.
  - Đổi mật khẩu và quên mật khẩu thu hồi mọi refresh token của tài khoản. Tài khoản bị khoá không refresh token được nữa.
  - Quên mật khẩu tạo mật khẩu ngẫu nhiên bằng `RandomNumberGenerator`, luôn đủ chữ, số và ký tự đặc biệt; mail được gửi trước khi lưu, SMTP lỗi thì mật khẩu cũ vẫn dùng được.
  - Tạo nhân viên cần quyền Admin (sửa một phần bug #1), mật khẩu đầu tiên ngẫu nhiên và gửi qua mail (sửa bug #15). Trường `isActive` khi tạo được dùng thay vì bị bỏ qua.
  - Username hoặc email trùng trả 400 có `code` (trước đây username trùng trả 500). Số điện thoại bắt buộc khi đăng ký.
  - Customer xem thông tin khách khác trả 403 (trước đây 500), kể cả khi id không tồn tại, để không lộ id nào có thật.
  - Avatar không còn bắt buộc khi khách sửa hồ sơ; ảnh được kiểm tra chữ ký file như module 1.
  - Staff sửa thông tin khách vãng lai cũng kiểm tra số điện thoại trùng.
- **Bug đã sửa thêm:**
  - Nhân viên sửa hồ sơ của mình tìm theo `EmployeeId = AccountId`, nên sửa nhầm người khác hoặc trả 404.
  - Đăng ký bằng số của khách vãng lai tạo 2 bản ghi Customer (bug #12).
  - Mail dùng port 587 và tài khoản cố định thay vì `EmailSettings.Port`, `EmailSettings.Username`; nội dung mail chưa encode HTML.
- **Còn để lại:** quên mật khẩu đổi mật khẩu ngay khi có người gọi với email đúng, ai biết email cũng làm được; nên chuyển sang link đặt lại có hạn (Phase 7, cùng rate limiting).

### Kết quả module 4 (ProductReview, QuestionAndAnswer)

- ProductReview chỉ đổi qua `Submit`, `Reply`, `Approve`, `EditContent`; câu trả lời của nhân viên do `review.Reply()` tạo ra, không tự lắp trong controller.
- Danh sách review và review trong trang sản phẩm dùng chung một projection, câu trả lời mới nhất lấy ngay trong cùng query (trước đây mỗi review thêm 1 query).
- **Thay đổi hành vi (có chủ ý):**
  - Số điện thoại người đánh giá chỉ hiện đủ cho Staff; khách xem thấy dạng `091****333`, ở cả `ProductReview/ByProduct` và chi tiết sản phẩm.
  - Gửi review phải có số điện thoại hợp lệ, số sao 1–5 và nội dung (trước đây không kiểm tra, số sao bất kỳ đều lưu).
  - Trả lời một câu trả lời trả 400. Khách sửa review không phải của mình trả 403 có `code`.
  - Q&A chỉ trả `id`, `question`, `answer`; không còn lộ các cột audit và xoá mềm. Câu hỏi tối đa 500 ký tự (trước đây quá dài thì 500).
- **Bug đã sửa thêm:** `replyReview.createAt` trong `ProductReview/ByProduct` luôn là `0001-01-01`.

### Kết quả module 5 (Voucher, FlashSale)

- Voucher, FlashSale, FlashSaleItem chỉ đổi qua factory và method. Quy tắc giảm giá nằm trong Domain: `Voucher.IsUsableAt`, `Voucher.DiscountFor` (giảm không vượt quá tổng tiền), sẽ được Checkout dùng ở module 9. `FlashSaleItem.Quantity` còn setter public vì Checkout đang trừ trực tiếp.
- Tạo flash sale cùng các sản phẩm lưu trong một `SaveChanges`, kiểm tra mọi sản phẩm bằng một query (trước đây mỗi sản phẩm một query và một lần lưu). Danh sách flash sale dùng chung một projection có ảnh chính, thay cho ba đoạn code chép lại.
- **Thay đổi hành vi (có chủ ý):**
  - Xoá flash sale và xoá sản phẩm khỏi flash sale cần quyền Staff (sửa phần còn lại của bug #1 với FlashSale).
  - Mã voucher trùng trả 400 có `code`, kể cả khi trùng với voucher đã xoá mềm (trước đây 500 vì unique index).
  - Voucher kiểm tra giá trị: giảm theo phần trăm không quá 100, ngày kết thúc sau ngày bắt đầu, số lượng không âm.
  - Hai flash sale trùng bất kỳ khoảng thời gian nào trong ngày đều bị từ chối (trước đây chỉ kiểm tra giờ bắt đầu, nên flash sale bắt đầu trước rồi chạy chồng lên vẫn lọt). Một sản phẩm chỉ xuất hiện một lần trong mỗi flash sale.
  - Danh sách voucher chỉ trả các trường của voucher, không còn lộ cột audit và xoá mềm. Sản phẩm không có ảnh chính trong flash sale có `imageUrl` là `null` thay vì đường dẫn thư mục.
  - `get-price-flashsale` với sản phẩm không tồn tại trả 404 có `code`.
- **Bug đã sửa thêm:** tạo flash sale có sản phẩm không tồn tại vẫn để lại flash sale rỗng nếu lỗi xảy ra ngoài transaction.

### Kết quả module 6 (Cart)

- `Cart` chỉ đổi qua `Create`, `Add`, `ChangeQuantity`; số lượng phải lớn hơn 0. Kiểm tra tồn kho dùng `Product.HasInStock`, dùng chung cho thêm và sửa giỏ (`CartStock.CheckAsync`).
- Xem giỏ hàng chạy một query, lấy luôn giá flash sale và ảnh chính (trước đây mỗi dòng hai query: N+1). Xoá một dòng và xoá cả giỏ dùng `ExecuteDelete`, không tải dữ liệu lên.
- **Thay đổi hành vi (có chủ ý):**
  - Thêm sản phẩm đã ẩn vào giỏ trả 400 `Cart.ProductUnavailable` (sửa bug #13).
  - Số lượng 0 hoặc âm khi thêm hoặc sửa giỏ trả 400 validation (trước đây lưu dòng có số lượng 0).
  - Lỗi trả ProblemDetails có `code` (`Cart.InsufficientStock`, `Cart.ItemNotFound`) thay vì chuỗi hoặc `{ message }`. Thông báo thành công giữ nguyên `{ message }`.

### Kết quả module 7 (Import)

- `Import` là aggregate: `Create` (chờ giao, chưa thanh toán), `AddLine` (tổng tiền tính trong Domain, mỗi sản phẩm một dòng), `Deliver`, `Cancel`, `MarkPaid`. Chuyển trạng thái sai bị chặn ngay trong Domain. Nhập kho dùng `Product.Restock`.
- Tạo phiếu nhập kiểm tra mọi sản phẩm bằng một query và lưu một lần (trước đây mỗi sản phẩm hai query, ba lần lưu trong transaction). Giao hàng cộng kho và đổi trạng thái trong cùng một lần lưu (trước đây hai lần lưu, lỗi giữa chừng thì kho đã cộng mà phiếu vẫn chờ). Danh sách và chi tiết dùng chung một projection.
- **Thay đổi hành vi (có chủ ý):**
  - Giao, huỷ hoặc thanh toán phiếu không đúng trạng thái trả 409 (`Import.NotPending`, `Import.NotPayable`) thay vì 404 "Import not found".
  - Mã phiếu không tồn tại trả 404 `Import.NotFound` (trước đây 200 với body rỗng).
  - Lỗi tạo phiếu trả ProblemDetails có `code`: `Import.SupplierNotFound`, `Import.MissingProduct`, `Import.ProductFromAnotherSupplier`, validation khi danh sách rỗng, trùng sản phẩm hoặc số lượng không dương (trước đây số lượng 0 hoặc âm vẫn lưu được).
  - Tài khoản staff không gắn với nhân viên (ví dụ admin) tạo phiếu nhận 403 `Import.NotAnEmployee` thay vì 500.

### Kết quả module 8 (Order)

- Máy trạng thái nằm trong `Order`: `CanMoveTo`/`MoveTo` chỉ cho đi tiếp một bước Pending → Processing → Shipping → Delivered; `Cancel` chỉ khi Pending, trả hàng về kho (`Product.Restock`) và hoàn điểm (`Customer.AddPoints`); `Refund` chỉ khi đơn đã huỷ và đã thanh toán. `Payment` có `MarkPaid`, `Refund`.
- Cột mới `Orders.PointsUsed` ghi số điểm đã dùng, để hoàn đúng khi huỷ. Migration `AddOrderPointsUsed` tính lại cho đơn cũ theo tỉ lệ lúc đặt (COD 10.000đ/điểm, VNPay 1.000đ/điểm); Checkout ghi cột này khi đặt đơn.
- Danh sách, lọc, chi tiết và đơn của khách dùng chung một projection, lấy ảnh chính trong cùng query (trước đây mỗi dòng sản phẩm một query: N+1). Mail báo trạng thái gửi sau khi lưu; mail lỗi chỉ ghi log, không làm hỏng request (trước đây fire-and-forget dùng `DbContext` đã dispose).
- `Order`, `Payment.Status`, `Customer.Point` còn setter public vì Checkout tạo đơn trực tiếp; chuyển private ở module 9.
- **Thay đổi hành vi (có chủ ý):**
  - Huỷ đơn hoàn lại điểm đã dùng (sửa bug #7). Đơn giao thành công được cộng điểm với mọi phương thức thanh toán (sửa bug #8).
  - `Order/Refund` cần quyền Staff (sửa phần hoàn tiền của bug #1).
  - Chuyển trạng thái sai, huỷ đơn không còn Pending, hoàn tiền đơn không đủ điều kiện trả 409 có `code` (`Order.InvalidTransition`, `Order.NotPending`, `Order.NotRefundable`) thay vì 400/404. Trạng thái không hợp lệ vẫn trả 400.
  - Phân trang dùng chung quy tắc: `pageNumber` < 1 hoặc `pageSize` ngoài 1–100 trả 400 (trước đây tự sửa về 1 và 10, `pageSize` không giới hạn).
  - Sản phẩm không có ảnh chính có `productImage` là `null` thay vì đường dẫn thư mục. Đơn có sản phẩm đã xoá mềm vẫn hiện đủ.

### Kết quả module 9 (Checkout + VNPay)

- `Order` là aggregate hoàn chỉnh, không còn setter public: `Place` → `AddLine` (trừ kho qua `Product.TakeFromStock`) → `ApplyVoucher` (`Voucher.Redeem`) → `RedeemPoints` (`Customer.SpendPoints`) → `Submit` (COD sinh khoản phải thu). Thanh toán online: `ConfirmOnlinePayment` (idempotent), `MarkPaymentFailed`. Huỷ đơn và thanh toán thất bại cùng trả lại kho, điểm và voucher. `Product.SellPrice`/`StockQuantity`, `FlashSaleItem.Quantity` (`Sell`), `Customer.Point`, `Payment` đều private.
- Ba luồng đặt hàng (giỏ COD, giỏ VNPay, khách vãng lai) dùng chung `OrderPlacement`: một query sản phẩm, một query flash sale, kiểm tra hết rồi mới đổi dữ liệu, lưu một lần (trước đây mỗi sản phẩm 3–4 query và một lần `SaveChanges` trong vòng lặp, ba bản code chép nhau). Mã đơn và mã phiếu nhập dùng chung `DailyCodes`.
- VNPay nằm sau `IPaymentGateway` (`VnPayGateway` ở Infrastructure, URL lấy từ cấu hình thay vì viết cứng). Chữ ký so sánh constant-time. Bỏ `VnPayLibrary`, `VNPayHelper`, `CheckoutDto`.
- Mail xác nhận gửi sau khi lưu; lỗi SMTP chỉ ghi log.
- **Thay đổi hành vi (có chủ ý):**
  - Một điểm = 10.000đ cho mọi phương thức (sửa bug #4), VNPay dùng điểm không cần voucher vẫn được giảm (sửa bug #5). Chỉ tiêu số điểm cần để trả hết đơn, phần dư giữ lại (trước đây mất toàn bộ điểm).
  - Callback VNPay gọi lại không tạo thêm Payment, không gửi thêm mail (sửa bug #3). Thanh toán thất bại trả lại kho, điểm, voucher, chỉ một lần (sửa bug #6).
  - **Bảo mật:** callback sai chữ ký trả 400 `Checkout.InvalidSignature` và không đổi gì (trước đây ai cũng có thể chuyển đơn VNPay bất kỳ sang `UnPaid` bằng một request giả).
  - Đặt hàng trừ số lượng voucher (sửa bug #9); huỷ đơn hoặc thanh toán thất bại trả lại voucher, và khách dùng lại được voucher đó.
  - Khách vãng lai có số điện thoại của thành viên nhận mail xác nhận (sửa bug #11). Lỗi SMTP không còn làm request trả 500 (sửa bug #14).
  - Khách vãng lai không dùng được điểm (trước đây ai biết số điện thoại của thành viên là tiêu được điểm của họ). Sản phẩm đã ẩn không mua được. Đặt hàng lỗi không còn để lại bản ghi khách vãng lai.
  - `cod` chỉ cho vai trò Customer, như `CreateVnPayPayment` (trước đây staff gọi thì 500). `check-voucher` trả các trường của voucher thay vì cả entity.
  - Lỗi trả ProblemDetails có `code` (`Checkout.EmptyCart`, `Checkout.OutOfStock`, `Checkout.ProductUnavailable`, `Checkout.VoucherUsed`, `Checkout.VoucherNotFound` 404, `Checkout.VoucherExpired`, `Checkout.VoucherOutOfStock`, `Checkout.NoPoints`, `Checkout.PaymentFailed`, `Checkout.PaymentClosed` 409). Voucher hết hạn báo "Voucher has expired." thay vì "Invalid voucher code".

### Kết quả module 10 (Statistics)

- Ba query `GetDailyStatistics`, `GetMonthlyStatistics`, `GetYearlyStatistics` dùng chung `StatisticsCalculator`: lọc theo khoảng `[from, to)` thay vì `.Date`/`.Month`/`.Year` nên SQL dùng được index. Ngày mặc định lấy từ `TimeProvider`. Bỏ `StatisticsResultDto`; controller chỉ gửi query.
- **Thay đổi hành vi (có chủ ý):** tháng ngoài 1–12 hoặc năm ngoài 1–9998 trả 400 ValidationProblemDetails (trước đây trả về 0 như thể kỳ đó không có doanh thu).

### Kết quả module 11 (Chatbot)

- Gemini và Qdrant chuyển sang Infrastructure sau `IChatModel` và `IVectorStore` (`GeminiClient`, `QdrantVectorStore`); file `qa.txt` đọc qua `IKnowledgeSource`, lịch sử hội thoại qua `IChatHistory` (Api lưu trong session). Model, URL, collection, kích thước vector lấy từ cấu hình `Gemini`/`Qdrant` thay vì viết cứng. API key gửi bằng header `x-goog-api-key` thay vì nằm trong URL.
- Hai chatbot (`api/Chatbot/send` không nhớ hội thoại, `api/ChatbotBase/send` + `historyy` có nhớ) dùng chung prompt (`ChatPrompts`), cách đọc ý định (`ChatIntent`) và tìm sản phẩm (`ChatProductSearch`: một query kèm ảnh chính, `Contains` thay `LIKE` tự ghép nên ký tự `%`/`_` của khách không còn là wildcard). Bỏ `GeminiService`, `QdrantService`, `HybridRagChatbotService`, `QADataService`, `VectorSearchService` (không dùng), `CosineSimilarity`, `SessionExtensions`, các DTO chatbot. Api không còn dùng `AppDbContext` trực tiếp.
- Index Q&A nhúng theo lô (`batchEmbedContents`, 100 câu một request) thay vì mỗi câu một request; id điểm lấy từ hash câu hỏi nên index lại thay thế chứ không nhân đôi dữ liệu.
- Thêm `ErrorType.Unavailable` → 503.
- **Thay đổi hành vi (có chủ ý):**
  - **Bảo mật:** `api/Admin/index`, `clear`, `search` chỉ cho Admin (sửa nốt bug #1; trước đây ai cũng xoá được toàn bộ dữ liệu chatbot). Lỗi không còn trả `ex.Message` cho client.
  - Tin nhắn rỗng hoặc dài hơn 1000 ký tự trả 400 ValidationProblemDetails trước khi gọi Gemini.
  - `ChatbotBase/send` khi Gemini lỗi trả 503 `Chatbot.Unavailable` (trước đây 400 kèm nguyên body lỗi của Google hoặc 500 kèm chi tiết exception); câu hỏi không được lưu vào lịch sử.
  - Số sản phẩm gợi ý: 1 khi hỏi rẻ nhất/đắt nhất, còn lại theo `limit` model trả về (mặc định 3, tối đa 10; trước đây một chatbot bỏ qua `limit`, chatbot kia không giới hạn). Không tìm thấy sản phẩm thì trả lời ngay, không gọi Gemini lần hai. Kết quả không sắp xếp theo giá thì ưu tiên sản phẩm mới.
  - Lịch sử chỉ giữ 50 tin gần nhất để session không phình. Sản phẩm trong `historyy` lưu dạng có cấu trúc thay vì chuỗi `|||` + JSON.
  - Bỏ model `gemini-robotics-er-1.5-preview` khỏi danh sách dự phòng; sản phẩm trong `api/Chatbot/send` không còn trường `description` (trước đây luôn `null`).

## Phase 6: Domain event + Outbox (3–4 ngày)

- **Việc phải đúng cùng lúc thì làm trong transaction**, ngay trong aggregate: trừ kho, trừ điểm, đánh dấu voucher đã dùng.
- **Tác dụng phụ thì làm sau khi commit**, qua outbox: lưu event vào `OutboxMessages` trong cùng transaction, `BackgroundService` xử lý và retry.

| Event | Việc cần xử lý |
|---|---|
| `OrderPlaced` | Gửi mail xác nhận (outbox) |
| `OrderCancelled` | Hoàn kho, hoàn điểm (trong transaction), gửi mail (outbox) |
| `OrderDelivered` | Cộng điểm thưởng |
| `PaymentSucceeded` | Chuyển đơn sang Paid, gửi mail |
| `ImportReceived` | Tăng tồn kho |
| `ProductChanged` | Index lại vector Qdrant (outbox) |

### Kết quả Phase 6

- `Order` ghi lại domain event khi thay đổi: `OrderPlaced` (đơn COD được gửi), `OrderPaid` (thanh toán online thành công, chỉ một lần), `OrderStatusChanged` (nhân viên chuyển bước, khách huỷ). Thanh toán thất bại không sinh event (trước đây cũng không gửi mail).
- `OutboxInterceptor` biến event thành dòng `OutboxMessages` trong cùng `SaveChanges`, nên đơn và event cùng được lưu hoặc cùng không. `OutboxProcessor` (chạy nền mỗi `Outbox:IntervalSeconds` giây, mặc định 10) đọc từng lô cũ trước, gọi `IDomainEventHandler<T>` ở Application, đánh dấu đã xử lý; lỗi thì tăng `Attempts`, lưu `Error` và thử lại ở lần sau, tối đa `Outbox:MaxAttempts` lần (mặc định 5).
- Mail đơn hàng chuyển sang `OrderConfirmationEmailHandler`, `OrderStatusEmailHandler`; năm use case đặt hàng/đổi trạng thái không còn gọi `IEmailService`, bỏ `OrderNotifications` và các `Include(Account)` chỉ dùng cho mail.
- Bảng việc ở trên, so với kết quả:
  - Trừ/hoàn kho, điểm, voucher và cộng điểm khi giao đã nằm trong aggregate từ Phase 5, chạy trong transaction; `ImportReceived` cũng vậy (`Import.Deliver` tăng tồn kho). Không cần event.
  - `ProductChanged` → index lại Qdrant: bỏ, vì Qdrant chỉ chứa Q&A trong `qa.txt`, sản phẩm được chatbot tìm bằng SQL.
- **Thay đổi hành vi (có chủ ý):** mail đơn hàng đến chậm vài giây (sau lần chạy kế tiếp của outbox) thay vì trong request. SMTP lỗi thì mail được gửi lại thay vì mất hẳn.
- **Còn để lại cho Phase 7:** dọn các dòng outbox đã xử lý (cleanup job); khi chạy nhiều instance cần khoá dòng (`UPDLOCK, READPAST`) để hai instance không gửi trùng.

## Phase 7: Hardening cho production (4–5 ngày)

- `rowversion` cho tồn kho Product và FlashSaleItem để tránh bán vượt số lượng khi flash sale.
- Bật forwarded headers sau reverse proxy để `AuditLogs.IpAddress` là IP thật của client.
- Job dọn dẹp: xoá file ảnh của bản ghi đã xoá mềm quá lâu, lưu trữ hoặc xoá `AuditLogs` cũ.
- Lưu thời gian dạng UTC thay vì `DateTime.Now` (cần migration chuyển dữ liệu cũ).
- Serilog log có cấu trúc kèm TraceId; health check `/health` cho DB và Qdrant.
- Rate limiting cho đăng nhập, quên mật khẩu và OTP; quên mật khẩu chuyển sang link đặt lại có hạn; CORS chỉ cho phép domain frontend; bỏ mount `docker.sock`.
- Giảm warning về 0 (hiện khoảng 210), rồi bật `TreatWarningsAsErrors`.
- Docker: gom file `.bak` cần khôi phục vào một thư mục riêng (hiện mount thẳng `data.bak`, thiếu file thì Docker tạo thư mục rỗng cùng tên), tách tên file sao lưu khỏi tên file khôi phục (`init-from-bak.sh` có thể lấy nhầm `ElectronicStore.bak` do `backup-db.sh` tạo ra).

### Kết quả Phase 7

**Bảo mật**

- Quên mật khẩu không đổi mật khẩu ngay nữa: `forgot-password` gửi link `{AppSettings:FrontendUrl}reset-password?token=…` (token 256 bit, DB chỉ lưu hash SHA-256, hết hạn sau `JwtSettings:PasswordResetTokenMinutes`, mặc định 30 phút). `POST api/Auth/reset-password` `{token, newPassword}` đặt mật khẩu mới, huỷ link và đăng xuất mọi thiết bị; link sai, đã dùng hoặc hết hạn trả 400 `Auth.InvalidResetToken`. Mật khẩu cũ vẫn dùng được cho tới khi link được dùng, nên người lạ yêu cầu reset không khoá được ai.
- `forgot-password` trả cùng một câu trả lời 200 dù email có đăng ký hay không (trước đây trả 400 `Auth.EmailNotFound`, ai cũng dò được email nào có tài khoản). Tài khoản bị khoá không nhận link.
- Rate limiting theo IP (`RateLimiting:*`): đăng nhập/đăng ký/refresh 10 lần mỗi phút, quên/đặt lại mật khẩu 5 lần mỗi 15 phút, chatbot 20 câu mỗi phút. Vượt thì trả 429 `RateLimit.Exceeded` kèm `Retry-After`.
- CORS chỉ cho các domain trong `Cors:AllowedOrigins` (trước đây mọi domain), có `AllowCredentials` để cookie session của chatbot đi được.
- Forwarded headers: IP client và scheme lấy từ `X-Forwarded-For`/`X-Forwarded-Proto` của các proxy khai báo trong `ForwardedHeaders:KnownProxies`/`KnownNetworks` (mặc định chỉ loopback), nên `AuditLogs.IpAddress` và rate limit dùng IP thật mà client không giả được.
- Bỏ mount `/var/run/docker.sock` vào container API (ai chiếm được API là điều khiển được cả máy).
- `api/Backup/start` (Admin) không còn khởi động container `sqlserver_backup_runner` qua `docker.sock`: API chạy thẳng `BACKUP DATABASE ... WITH CHECKSUM` bằng kết nối sẵn có, ghi vào `Backup:Directory` trên máy SQL Server (mặc định `/var/opt/mssql/backup`, rclone đẩy lên Drive như cũ). Mỗi lần sao lưu là một file riêng `ElectronicStore-yyyyMMdd-HHmmss.bak`, không ghi đè file mà `init-from-bak.sh` dùng để khôi phục. Câu trả lời đổi thành "Backup '<tên file>' created successfully."; lỗi trả 500 ProblemDetails thay vì nội dung exception. Bỏ package `Docker.DotNet` và `SendGrid` (không dùng).
- **Thay đổi API (có chủ ý):** frontend cần trang `reset-password` đọc `token` trên URL và gọi endpoint mới; câu trả lời của `forgot-password` đổi thành "If the email is registered, a password reset link has been sent to it.".

**Chống bán vượt tồn kho**

- `Product` và `FlashSaleItem` có cột `rowversion`. Hai request cùng trừ kho một sản phẩm (hai người mua món cuối, flash sale) thì request lưu sau bị từ chối thay vì ghi đè số tồn của request trước; cả đơn hàng của request đó không được lưu.
- `DbUpdateConcurrencyException` trả 409 `Concurrency.Conflict` ("please try again") thay vì 500. Sửa sản phẩm từ trang quản trị dựa trên dữ liệu cũ cũng nhận 409 như vậy.

**Log và health check**

- Serilog thay logger mặc định, cấu hình ở mục `Serilog`: production ghi JSON có cấu trúc (mỗi dòng kèm `@tr` là TraceId, đúng TraceId trả về trong ProblemDetails lỗi), Development ghi dạng dễ đọc. Mỗi request có một dòng log tóm tắt (method, path, status, thời gian).
- `GET /health/live`: tiến trình còn chạy. `GET /health`: `{status, checks: {database, qdrant}}`; database hỏng thì 503, Qdrant không tới được chỉ `Degraded` (200) vì chỉ chatbot cần nó. Không lộ chi tiết lỗi hay địa chỉ máy chủ.

**Thời gian**

- Thời gian kỹ thuật lưu UTC: `CreatedAt`/`UpdatedAt`/`DeletedAt` (trước đây interceptor ghi giờ server, còn giá trị mặc định của cột lại là `sysutcdatetime()`, hai loại lẫn nhau), hạn refresh token, hạn link đặt lại mật khẩu, outbox, `AuditLogs.TimestampUtc`.
- Thời gian nghiệp vụ vẫn là giờ cửa hàng (ngày đặt đơn, ngày nhập, khung giờ flash sale/voucher, mã đơn `ddMMyyyy…`, thống kê theo ngày/tháng/năm), vì frontend gửi và hiển thị chúng như giờ Việt Nam không kèm múi giờ; đổi sang UTC sẽ phải đổi API. Giờ cửa hàng lấy từ `AppSettings:TimeZone` (mặc định `Asia/Ho_Chi_Minh`) qua `StoreTimeProvider`, không còn phụ thuộc `TZ` của container, nên bỏ đoạn đặt `TZ` trong `Dockerfile`.
- Không có migration chuyển dữ liệu: database production chưa từng chạy code Phase 4 trở đi (các dòng cũ chỉ có `CreatedAt` mặc định, vốn đã là UTC). Database dev đã chạy Phase 4–6 có thể lệch 7 giờ ở các cột trên với những dòng tạo trước thay đổi này.

**Dọn dẹp**

- Job chạy nền mỗi `Maintenance:IntervalHours` (mặc định 24 giờ): xoá mail outbox đã gửi quá `ProcessedOutboxRetentionDays` (7 ngày), audit log quá `AuditLogRetentionDays` (365 ngày), và file ảnh của thương hiệu, danh mục, banner, sản phẩm đã xoá mềm quá `DeletedImageRetentionDays` (90 ngày). Bản ghi vẫn giữ (đơn hàng và lịch sử còn trỏ tới), khôi phục được nhưng không còn ảnh.
- Outbox khoá dòng khi lấy (`UPDLOCK, READPAST, ROWLOCK` trong transaction): chạy nhiều instance API thì mỗi mail vẫn chỉ gửi một lần.

**Build**

- `TreatWarningsAsErrors` bật cho mọi project, build hiện 0 warning.
- Nâng các package có lỗ hổng đã công bố: EF Core 8.0.11 (kéo `Microsoft.Data.SqlClient`, `Azure.Identity`, `Microsoft.Extensions.Caching.Memory` bản đã vá), `System.IdentityModel.Tokens.Jwt` 7.1.2, `JwtBearer` 8.0.11. Bỏ `Microsoft.AspNetCore.Session` 2.3.0 và `Microsoft.Extensions.Http` vì đã có sẵn trong ASP.NET Core 8. `dotnet list package --vulnerable --include-transitive` không còn gì.

**Docker**

- File để khôi phục chuyển sang thư mục riêng `docker-assets/restore` (mount vào SQL Server, nơi lệnh `RESTORE` thực sự đọc file). Trước đây `data.bak` được mount thẳng như một file vào thư mục backup: thiếu file thì Docker tạo ra một thư mục tên `data.bak`, và `init-from-bak.sh` còn có thể lấy nhầm `ElectronicStore.bak` mà job backup vừa ghi đè.
- `backup-db.sh` không còn ghi đè `ElectronicStore.bak`: mỗi lần một file `ElectronicStore_<giờ UTC>.bak`, ghi tạm rồi đổi tên để uploader không đẩy file dở, thêm `CHECKSUM`, báo lỗi đúng khi `BACKUP` thất bại. `backup-scheduler.sh` gọi lại `backup-db.sh` thay vì chép logic. `sqlserver-backup` chỉ chạy khi gọi (`--profile backup`), không chạy mỗi lần `up`.
- `.gitattributes` giữ LF cho `*.sh`, nên clone trên Windows vẫn chạy được trong container Linux.

### Response chung (sau Phase 7)

**Thay đổi API (có chủ ý, frontend phải sửa mọi chỗ gọi API).** Mọi response, thành công hay lỗi, đều có cùng một khung:

```json
{ "success": true, "data": { ... }, "message": null, "error": null, "traceId": "00-4bf9..." }
{ "success": false, "data": null, "message": "Brand not found.", "error": { "code": "Brand.NotFound", "details": null }, "traceId": "..." }
```

- `data` là dữ liệu trước đây nằm thẳng trong body. `message` là câu thông báo cho người dùng (trước đây là chuỗi trần hoặc `{ message }`). `error.code` là mã ổn định để frontend rẽ nhánh, `error.details` liệt kê lỗi theo từng trường khi dữ liệu không hợp lệ (`Validation.Failed`).
- Lỗi do framework sinh ra cũng dùng khung này: 401 `Auth.Unauthenticated`, 403 `Auth.Forbidden`, route không tồn tại 404 `Request.NotFound`, 405, 415, 429 `RateLimit.Exceeded`, JSON hỏng 400 `Validation.Failed`, lỗi không bắt được 500 `Server.Error`. Không còn `application/problem+json`.
- Code: `Api/Responses` (`ApiResponse`, `ApiError`, `ApiErrorCodes`). Controller chỉ dùng `Success`/`FromResult`/`Failure` của `ApiController`. Lỗi ngoài controller đi qua `ApiResponseProblemWriter` (thay writer ProblemDetails mặc định) và `UseStatusCodePages`, lỗi model binding qua `InvalidModelStateResponseFactory`.
- `/health` và `/health/live` giữ dạng riêng `{ status, checks }` vì dành cho Docker/giám sát, không phải frontend.

Những endpoint đổi thêm ngoài việc bọc khung:

- Phân trang thống nhất một dạng `data: { items, page, pageSize, totalCount, totalPages, hasNextPage }` cho sản phẩm, khách hàng, nhân viên, đơn hàng, audit log, thùng rác. Trước đây có ba dạng (`{ totalItems, pageNumber, pageSize, totalPages, data }`, `{ pageNumber, pageSize, totalRecords, totalPages, data }` của đơn hàng, và dạng của `PagedList`).
- `GET api/Cart` luôn trả mảng: giỏ trống là `data: []` kèm `message: "Your cart is empty."` (trước đây trả `{ message }` thay cho mảng).
- `POST api/Products`, `POST api/Employee`: id mới nằm ở `data` (trước đây `{ productId, message }`, `{ message, employeeID }`).
- `POST api/Checkout/cod`: đơn vừa đặt ở `data`, `message: "Order placed successfully."`. `POST api/Checkout/Payment-without-login`: `data: { order, paymentUrl }` (một trong hai có giá trị). `GET api/Checkout/VnPayReturn`: đơn đã thanh toán ở `data`. `POST api/Checkout/CreateVnPayPayment`: `data: { paymentUrl }`.
- `PUT api/Order/update-status`, `POST api/Order/CancelOrder`, `PUT api/Order/Refund`: chỉ còn `message` (bỏ `orderCode`/`newStatus` lặp lại từ request).
- `POST api/Admin/index`: `data: { totalDocuments, indexedDocuments }`. `POST api/Admin/search`: `data` là mảng câu hỏi/đáp tìm được (bỏ `query`, `foundContexts`). Bỏ cờ `success` riêng của các endpoint Admin chatbot.
- `POST api/Backup/start`: `data` là tên file backup.
- `GET api/FlashSale/get-price-flashsale`: `data` là giá (trước đây là số trần).
- `PUT api/Voucher/{id}` và `POST api/recycle-bin/{bin}/{id}/restore` trả 200 kèm `message` thay vì 204.
- Sửa câu thông báo cho đúng chính tả và đồng nhất (`"Delete susscess"`, `"Created Success"`, `"Update Success!"`... thành `"<Đối tượng> created/updated/deleted successfully."`).

### Cache (sau Phase 7)

- **Đọc:** query nào cache được thì khai báo `ICacheableQuery` (key, tag, thời gian sống). `CachingBehavior` của MediatR đọc hoặc ghi cache, handler không đổi. Chỉ cache kết quả thành công; lỗi (ví dụ không tìm thấy) luôn tính lại.
- **Đang cache:** danh sách thương hiệu, danh mục, banner, nhà cung cấp, Q&A (30 phút, xoá ngay khi sửa); danh sách sản phẩm (5 trang đầu) và chi tiết sản phẩm (1 phút).
- **Không cache:** tìm kiếm sản phẩm (mỗi từ khoá một key, ít khi trúng), tồn kho, giỏ hàng, đơn hàng, giá lúc thanh toán, mọi dữ liệu theo người dùng.
- **Xoá cache:** command khai báo `ICacheInvalidatingCommand` với các tag bị ảnh hưởng; `CacheInvalidationBehavior` xoá sau khi command thành công. Ví dụ sửa thương hiệu xoá `brands` và `products` (sản phẩm hiện tên thương hiệu); flash sale, đánh giá, nhập hàng đã giao xoá `products`; khôi phục từ thùng rác xoá tất cả.
- **Có thể cũ tối đa 1 phút:** tồn kho, số đã bán (đổi theo từng đơn hàng) và giá flash sale lúc bắt đầu/kết thúc (đổi theo giờ, không qua command) trên danh sách và chi tiết sản phẩm. Thanh toán luôn đọc tồn kho và giá thật từ database.
- **Nhân viên và khách có cache riêng** cho sản phẩm (nhân viên thấy giá nhập). Sắp xếp được chuẩn hoá trước khi làm key, trang sâu không cache, nên request lạ không làm phình cache.
- **Hạ tầng:** `HybridCache` (Microsoft.Extensions.Caching.Hybrid 9.10): RAM của từng instance, cộng Redis khi đặt `ConnectionStrings:Redis`. Nhiều request cùng lúc cho một key chỉ chạy một truy vấn. Không có Redis thì chỉ dùng RAM (chạy local, test). Docker có service `redis` (không mở cổng ra ngoài, có mật khẩu `REDIS_PASSWORD`, tối đa 256 MB, không ghi đĩa). Khi có Redis, session của chatbot cũng nằm trong Redis.
- **Redis gặp sự cố:** API vẫn chạy, `/health` báo `Degraded`, request không chờ Redis (`FailFast`). Trong lúc đó thay đổi có thể mất tới `Cache:LocalExpirationSeconds` (60 giây) mới hiện, vì không xoá được cache theo tag.
- Cache lưu JSON riêng, giữ nguyên mọi field (kể cả field mà response ẩn với khách), và factory chạy trong ngữ cảnh của request gọi (HybridCache có thể chạy nó ở luồng khác, làm mất thông tin người dùng hiện tại).

---

## Quy tắc mỗi PR

- Nhỏ (dưới khoảng 400 dòng thay đổi), đúng một việc, commit theo `type(scope): mô tả` (xem `AGENTS.MD`).
- CI xanh, test Phase 1 vẫn pass. Nếu buộc phải sửa test thì giải thích lý do trong PR.
- Không đổi API contract. Nếu bắt buộc phải đổi thì làm `/api/v2`.

## Rủi ro

| Rủi ro | Cách giảm |
|---|---|
| Sai nghiệp vụ tiền (voucher, điểm, flash sale) | Test Phase 1, chuyển Checkout gần cuối |
| Migration code-first lệch với DB thật | Tạo baseline migration rồi so schema hai bên |
| Bỏ dở giữa chừng như lần trước | Chuyển từng module, `develop` luôn chạy được |

Ước tính tổng: khoảng 8–10 tuần nếu làm bán thời gian.
