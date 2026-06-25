# MedicalBooking — Website Đặt Lịch Khám Bệnh Ngoài Giờ

## Tổng quan

Xây dựng hệ thống **đặt lịch khám bệnh ngoài giờ** hoàn chỉnh bằng ASP.NET Core MVC 8.0 với clean architecture. Hệ thống phục vụ 4 vai trò: **Admin, Bác sĩ, Bệnh nhân, Lễ tân** — hỗ trợ đặt lịch khám tư vấn, ngoài giờ hành chính, cấp cứu ban đêm.

> [!IMPORTANT]
> Project rất lớn (~150+ files). Tôi sẽ chia thành **6 Phase chính**, mỗi phase có nhiều sub-tasks. Mỗi phase sẽ được thực hiện tuần tự và có thể build/chạy được ngay sau khi hoàn thành.

---

## User Review Required

> [!WARNING]
> **Quy mô project**: Với ~150+ files C#, ~30+ Views, ~15+ Services, đây là project rất lớn. Tôi sẽ implement đầy đủ nhưng cần thời gian đáng kể. Bạn có muốn tôi ưu tiên module nào trước không?

> [!IMPORTANT]
> **API Keys**: Các service bên thứ 3 (SendGrid, Twilio, VNPay, Cloudinary, Google Maps) sẽ được config qua `appsettings.json` với placeholder values. Bạn cần thay bằng key thật khi deploy.

> [!IMPORTANT]
> **Database**: Tôi sẽ dùng SQL Server LocalDB cho development. Migration sẽ được tạo tự động. Bạn cần có SQL Server LocalDB hoặc SQL Server Express đã cài.

---

## Open Questions

> [!IMPORTANT]
> 1. **Ngôn ngữ code**: Comments và variable names bằng tiếng Anh, UI text bằng tiếng Việt có dấu — đúng không?
> 2. **.NET SDK version**: Bạn đã cài .NET 8.0 SDK chưa? Tôi cần verify trước khi tạo project.
> 3. **SQL Server**: Bạn dùng LocalDB hay SQL Server Express?

---

## Kiến trúc Solution

```
MedicalBooking.sln
│
├── MedicalBooking.Core/              ← Entities, Interfaces, DTOs, Enums, ViewModels
│   ├── Entities/                     ← Domain models (ApplicationUser, DoctorProfile, etc.)
│   ├── Enums/                        ← AppointmentStatus, PaymentMethod, etc.
│   ├── Interfaces/                   ← IRepository<T>, IUnitOfWork, Service interfaces
│   ├── DTOs/                         ← Data Transfer Objects
│   └── ViewModels/                   ← ViewModels for MVC views
│
├── MedicalBooking.Infrastructure/    ← Data access, External services
│   ├── Data/                         ← DbContext, Configurations (Fluent API), Seed
│   ├── Repositories/                 ← Generic + specific repositories
│   ├── Services/                     ← Business logic implementations
│   └── External/                     ← VNPay, SendGrid, Twilio, Cloudinary clients
│
├── MedicalBooking.Web/               ← ASP.NET Core MVC (presentation layer)
│   ├── Controllers/                  ← All controllers (Home, Account, Appointment, etc.)
│   ├── Views/                        ← Razor views organized by controller
│   ├── Hubs/                         ← SignalR hubs
│   ├── Middleware/                   ← Global exception handler, request logging
│   ├── Filters/                      ← Action filters, authorization
│   ├── wwwroot/                      ← Static files (CSS, JS, images)
│   └── Areas/                        ← Admin, Doctor, Receptionist areas
│
├── MedicalBooking.Common/            ← Shared utilities
│   ├── Constants/                    ← Role names, policy names, etc.
│   ├── Helpers/                      ← String helpers, date helpers
│   └── Extensions/                   ← Service collection extensions, string extensions
│
└── MedicalBooking.Tests/             ← xUnit tests
    ├── UnitTests/                    ← Service unit tests
    └── IntegrationTests/             ← Controller integration tests
```

---

## Proposed Changes

### Phase 1: Foundation — Solution, Database, Identity (Priority: CRITICAL)

Tạo solution structure, database schema, và hệ thống xác thực.

---

#### [NEW] MedicalBooking.sln
- Solution file chứa tất cả 5 projects
- Tạo bằng `dotnet new sln`

#### [NEW] MedicalBooking.Core/
Core domain layer — không phụ thuộc bất kỳ infrastructure nào.

| File | Mô tả |
|------|--------|
| `Entities/ApplicationUser.cs` | Extends IdentityUser, thêm FullName, Address, AvatarUrl, etc. |
| `Entities/DoctorProfile.cs` | Hồ sơ bác sĩ: chuyên khoa, bằng cấp, giá khám, verified status |
| `Entities/Clinic.cs` | Phòng khám: tên, địa chỉ, tọa độ GPS, ảnh |
| `Entities/DoctorClinic.cs` | Many-to-many: bác sĩ ↔ phòng khám |
| `Entities/DoctorSchedule.cs` | Lịch làm việc ngoài giờ của bác sĩ + RowVersion |
| `Entities/TimeSlot.cs` | Khung giờ cụ thể trong ngày + RowVersion (concurrency) |
| `Entities/Appointment.cs` | Lịch hẹn khám bệnh + RowVersion |
| `Entities/Payment.cs` | Thanh toán (VNPay, MoMo, COD, etc.) |
| `Entities/MedicalRecord.cs` | Hồ sơ bệnh án sau khám |
| `Entities/Prescription.cs` | Đơn thuốc |
| `Entities/Review.cs` | Đánh giá bác sĩ 1-5 sao |
| `Entities/Notification.cs` | Thông báo hệ thống |
| `Entities/DiscountCode.cs` | Mã giảm giá |
| `Enums/AppointmentStatus.cs` | Pending → Confirmed → InProgress → Completed/Cancelled/NoShow |
| `Enums/PaymentMethod.cs` | VNPay, MoMo, COD, BankTransfer, Insurance |
| `Enums/PaymentStatus.cs` | Pending, Paid, Failed, Refunded |
| `Enums/ReviewStatus.cs` | Pending, Approved, Rejected |
| `Enums/NotificationType.cs` | AppointmentReminder, Confirmation, etc. |
| `Interfaces/IRepository.cs` | Generic repository interface |
| `Interfaces/IUnitOfWork.cs` | Unit of Work pattern |
| `Interfaces/Services/*.cs` | 10+ service interfaces |

#### [NEW] MedicalBooking.Infrastructure/
Data access và business logic.

| File | Mô tả |
|------|--------|
| `Data/ApplicationDbContext.cs` | DbContext với Fluent API cho tất cả entities |
| `Data/Configurations/*.cs` | Entity configurations (indexes, relationships, RowVersion) |
| `Data/DbInitializer.cs` | Seed data: roles, admin, 5 bác sĩ, 3 phòng khám, 3 bệnh nhân, etc. |
| `Repositories/GenericRepository.cs` | CRUD operations |
| `Repositories/UnitOfWork.cs` | Transaction management |

#### [NEW] MedicalBooking.Common/
| File | Mô tả |
|------|--------|
| `Constants/Roles.cs` | "Admin", "Doctor", "Patient", "Receptionist" |
| `Constants/Policies.cs` | Policy names |
| `Helpers/DateTimeHelper.cs` | UTC ↔ Vietnam timezone |
| `Extensions/ServiceCollectionExtensions.cs` | DI registration helpers |

#### [NEW] MedicalBooking.Web/
| File | Mô tả |
|------|--------|
| `Program.cs` | Service registration (DbContext, Identity, AutoMapper, SignalR, Hangfire, etc.) |
| `appsettings.json` | Connection strings + API key placeholders |
| `appsettings.Development.json` | Development overrides |

---

### Phase 2: Authentication & Core UI (~20 files)

Trang đăng nhập/đăng ký, layout, trang chủ.

---

#### [NEW] MedicalBooking.Web/Controllers/
| File | Mô tả |
|------|--------|
| `HomeController.cs` | Trang chủ, giới thiệu, liên hệ, chính sách |
| `AccountController.cs` | Đăng ký, đăng nhập, đổi mật khẩu, hồ sơ |

#### [NEW] MedicalBooking.Web/Views/
| File | Mô tả |
|------|--------|
| `Shared/_Layout.cshtml` | Layout chính: navbar responsive, notification bell, footer |
| `Shared/_DoctorLayout.cshtml` | Sidebar + topbar cho Doctor area |
| `Shared/_AdminLayout.cshtml` | Sidebar + topbar cho Admin area |
| `Shared/_ReceptionistLayout.cshtml` | Layout cho Lễ tân |
| `Shared/_NotificationPartial.cshtml` | Bell icon + dropdown SignalR |
| `Shared/_LoginPartial.cshtml` | Login/Register buttons hoặc User avatar |
| `Home/Index.cshtml` | Hero banner, dịch vụ, bác sĩ nổi bật, testimonials |
| `Home/About.cshtml` | Giới thiệu |
| `Home/Contact.cshtml` | Liên hệ + form |
| `Home/Policy.cshtml` | Chính sách bảo mật |
| `Account/Login.cshtml` | Form đăng nhập |
| `Account/Register.cshtml` | Form đăng ký bệnh nhân |
| `Account/Profile.cshtml` | Xem/sửa hồ sơ |
| `Account/ForgotPassword.cshtml` | Quên mật khẩu |
| `Account/ChangePassword.cshtml` | Đổi mật khẩu |

#### [NEW] MedicalBooking.Web/wwwroot/
| File | Mô tả |
|------|--------|
| `css/site.css` | Custom CSS: color palette, gradients, animations, glassmorphism |
| `js/site.js` | Common JS utilities |
| `js/notification.js` | SignalR notification handler |

---

### Phase 3: Core Booking Flow (~30 files)

Module đặt lịch, quản lý slot, thanh toán — trái tim của hệ thống.

---

#### [NEW] MedicalBooking.Infrastructure/Services/
| File | Mô tả |
|------|--------|
| `AppointmentService.cs` | Tạo, hủy, cập nhật lịch hẹn |
| `DoctorService.cs` | Quản lý hồ sơ, tìm kiếm bác sĩ |
| `SlotService.cs` | **ReserveSlot** với optimistic concurrency + retry logic |
| `PaymentService.cs` | VNPay URL generation, callback processing, refund |
| `ClinicService.cs` | CRUD phòng khám, tìm nearby (Google Maps) |
| `DiscountCodeService.cs` | Validate, apply discount |

#### [NEW] MedicalBooking.Infrastructure/External/
| File | Mô tả |
|------|--------|
| `VNPayService.cs` | Tạo URL thanh toán VNPay sandbox, verify checksum |
| `CloudinaryService.cs` | Upload/delete ảnh bác sĩ, chứng chỉ |

#### [NEW] MedicalBooking.Web/Controllers/
| File | Mô tả |
|------|--------|
| `AppointmentController.cs` | Tìm bác sĩ, chọn slot, tạo lịch, xem lịch |
| `PaymentController.cs` | Trang thanh toán, VNPay callback, hóa đơn PDF |
| `DoctorRegistrationController.cs` | Form đăng ký bác sĩ mới |

#### [NEW] MedicalBooking.Web/Views/
| File | Mô tả |
|------|--------|
| `Appointment/Search.cshtml` | Tìm bác sĩ: filter chuyên khoa, địa chỉ, giá + Google Maps |
| `Appointment/SelectSlot.cshtml` | Calendar + time slot grid (realtime SignalR) |
| `Appointment/Create.cshtml` | Form nhập triệu chứng, BHYT, tính tiền |
| `Appointment/Confirm.cshtml` | Xác nhận + timeline trạng thái realtime |
| `Appointment/MyAppointments.cshtml` | Danh sách lịch hẹn bệnh nhân |
| `Appointment/Detail.cshtml` | Chi tiết 1 lịch hẹn |
| `Payment/Checkout.cshtml` | Chọn phương thức thanh toán |
| `Payment/Success.cshtml` | Thanh toán thành công |
| `Payment/Failed.cshtml` | Thanh toán thất bại |
| `DoctorRegistration/Register.cshtml` | Form đăng ký bác sĩ + upload chứng chỉ |

#### [NEW] MedicalBooking.Web/Hubs/
| File | Mô tả |
|------|--------|
| `AppointmentHub.cs` | SignalR hub: slot updates, status updates, notifications |

#### [NEW] MedicalBooking.Web/wwwroot/js/
| File | Mô tả |
|------|--------|
| `appointment.js` | SignalR client: realtime slot updates |
| `payment.js` | Payment form handling |
| `maps.js` | Google Maps integration |

---

### Phase 4: Role-Specific Portals (~40 files)

Dashboard cho Bác sĩ, Lễ tân, Admin.

---

#### [NEW] Doctor Area (MedicalBooking.Web/Areas/Doctor/)
| File | Mô tả |
|------|--------|
| `Controllers/DashboardController.cs` | Dashboard bác sĩ |
| `Controllers/ScheduleController.cs` | Quản lý lịch làm việc |
| `Controllers/PatientController.cs` | Danh sách + chi tiết bệnh nhân |
| `Controllers/MedicalRecordController.cs` | Ghi bệnh án + kê đơn |
| `Controllers/StatisticsController.cs` | Thống kê doanh thu, rating |
| `Controllers/ReviewController.cs` | Xem đánh giá |
| `Controllers/ProfileController.cs` | Sửa hồ sơ bác sĩ |
| `Views/Dashboard/Index.cshtml` | Cards KPI + bệnh nhân hôm nay + calendar |
| `Views/Schedule/Index.cshtml` | Quản lý ca + form thêm ca |
| `Views/Patient/List.cshtml` | DataTable bệnh nhân |
| `Views/Patient/Detail.cshtml` | Chi tiết + form bệnh án + đơn thuốc |
| `Views/Statistics/Index.cshtml` | Chart.js biểu đồ |

#### [NEW] Receptionist Area (MedicalBooking.Web/Areas/Receptionist/)
| File | Mô tả |
|------|--------|
| `Controllers/DashboardController.cs` | Dashboard lễ tân |
| `Controllers/CheckInController.cs` | Check-in bệnh nhân |
| `Views/Dashboard/Index.cshtml` | Lịch hôm nay |
| `Views/CheckIn/Today.cshtml` | Danh sách check-in + nút xác nhận |

#### [NEW] Admin Area (MedicalBooking.Web/Areas/Admin/)
| File | Mô tả |
|------|--------|
| `Controllers/DashboardController.cs` | Dashboard tổng quan |
| `Controllers/DoctorVerificationController.cs` | Duyệt/từ chối bác sĩ |
| `Controllers/ClinicController.cs` | CRUD phòng khám |
| `Controllers/PatientController.cs` | Quản lý bệnh nhân |
| `Controllers/AppointmentController.cs` | Quản lý lịch hẹn |
| `Controllers/ReviewController.cs` | Duyệt đánh giá |
| `Controllers/PaymentController.cs` | Quản lý thanh toán |
| `Controllers/DiscountCodeController.cs` | CRUD mã giảm giá |
| `Controllers/ReportController.cs` | Báo cáo + Chart.js |
| `Views/Dashboard/Index.cshtml` | KPI cards + charts |
| `Views/DoctorVerification/List.cshtml` | Danh sách duyệt + modal |
| `Views/Clinic/Index.cshtml` | CRUD phòng khám |
| `Views/Review/Manage.cshtml` | Duyệt/từ chối review |
| `Views/DiscountCode/Manage.cshtml` | CRUD mã giảm giá |
| `Views/Report/Index.cshtml` | Báo cáo tổng hợp |

---

### Phase 5: Background Jobs, Notifications, PDF (~15 files)

Hangfire jobs, SendGrid/Twilio, iTextSharp PDF.

---

#### [NEW] MedicalBooking.Infrastructure/Services/
| File | Mô tả |
|------|--------|
| `NotificationService.cs` | Email (SendGrid), SMS (Twilio), SignalR push, DB log |
| `ReportService.cs` | Doanh thu, thống kê, export PDF |
| `MedicalRecordService.cs` | CRUD bệnh án + đơn thuốc |
| `ReviewService.cs` | Tạo, duyệt, từ chối review |
| `PdfService.cs` | iTextSharp: hóa đơn, giấy giới thiệu, bệnh án |

#### [NEW] MedicalBooking.Infrastructure/External/
| File | Mô tả |
|------|--------|
| `SendGridEmailService.cs` | Gửi email qua SendGrid API |
| `TwilioSmsService.cs` | Gửi SMS qua Twilio API |

#### [NEW] MedicalBooking.Infrastructure/Jobs/
| File | Mô tả |
|------|--------|
| `RemindAppointmentJob.cs` | Nhắc lịch 24h trước |
| `RemindDoctorCheckInJob.cs` | Nhắc bác sĩ check-in 1h trước |
| `AutoCancelNoShowJob.cs` | Tự hủy + hoàn tiền sau 15 phút |
| `CleanupExpiredSlotsJob.cs` | Dọn slot cũ (>3 tháng) |
| `MonthlyReportJob.cs` | Báo cáo tháng gửi email |

---

### Phase 6: Testing, Polish, Error Handling (~15 files)

---

#### [NEW] MedicalBooking.Web/Middleware/
| File | Mô tả |
|------|--------|
| `GlobalExceptionHandlerMiddleware.cs` | Catch all exceptions, log Serilog, return error page |

#### [NEW] MedicalBooking.Web/Views/Shared/
| File | Mô tả |
|------|--------|
| `Error.cshtml` | Trang lỗi 500 đẹp |
| `NotFound.cshtml` | Trang 404 đẹp |
| `AccessDenied.cshtml` | Trang 403 |

#### [NEW] MedicalBooking.Web/Filters/
| File | Mô tả |
|------|--------|
| `ValidateModelAttribute.cs` | Auto validate ModelState |

#### [NEW] MedicalBooking.Core/Validators/
| File | Mô tả |
|------|--------|
| `AppointmentValidator.cs` | FluentValidation cho appointment creation |
| `DoctorRegistrationValidator.cs` | Validate đăng ký bác sĩ |
| `ReviewValidator.cs` | Validate đánh giá |

#### [NEW] MedicalBooking.Tests/
| File | Mô tả |
|------|--------|
| `UnitTests/SlotServiceTests.cs` | Test optimistic concurrency |
| `UnitTests/AppointmentServiceTests.cs` | Test booking flow |
| `UnitTests/PaymentServiceTests.cs` | Test VNPay checksum |
| `IntegrationTests/AppointmentFlowTests.cs` | End-to-end booking test |

---

## NuGet Packages

### MedicalBooking.Core
```
- FluentValidation (11.x)
- AutoMapper (13.x)
```

### MedicalBooking.Infrastructure
```
- Microsoft.EntityFrameworkCore (8.0.x)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.x)
- Microsoft.EntityFrameworkCore.Tools (8.0.x)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore (8.0.x)
- Hangfire.Core + Hangfire.SqlServer (1.8.x)
- SendGrid (9.x)
- Twilio (7.x)
- CloudinaryDotNet (1.x)
- iTextSharp.LGPLv2.Core (3.x)
- Serilog.Extensions.Logging (8.x)
- Serilog.Sinks.File (5.x)
- AutoMapper.Extensions.Microsoft.DependencyInjection
```

### MedicalBooking.Web
```
- Microsoft.AspNetCore.SignalR (8.0.x)
- Hangfire.AspNetCore (1.8.x)
- Serilog.AspNetCore (8.x)
```

### MedicalBooking.Tests
```
- xunit (2.x)
- Moq (4.x)
- Microsoft.EntityFrameworkCore.InMemory (8.0.x)
```

---

## Design Decisions

| Quyết định | Lý do |
|------------|-------|
| **Areas** cho Doctor/Admin/Receptionist | Tách biệt controllers + views, clean routing |
| **Generic Repository + Unit of Work** | Reusable CRUD, transaction consistency |
| **RowVersion trên TimeSlot + Appointment** | Optimistic concurrency — tránh double booking |
| **SignalR groups theo appointmentId** | Chỉ broadcast cho người liên quan |
| **Hangfire SQL Storage** | Persist jobs qua restart, dashboard built-in |
| **AutoMapper Profiles** | Tách mapping logic khỏi controllers |
| **FluentValidation** | Complex business rules (date ranges, BHYT format) |
| **Serilog structured logging** | Query-friendly logs, file sink cho dev |
| **URL slug tiếng Việt không dấu** | SEO-friendly, consistent routing |
| **Soft delete via IsActive flag** | Medical compliance — không xóa dữ liệu |
| **UTC storage + VN timezone display** | Multi-timezone support |

---

## Verification Plan

### Automated Tests
```bash
# Build solution
dotnet build MedicalBooking.sln

# Run migrations
dotnet ef database update --project MedicalBooking.Infrastructure --startup-project MedicalBooking.Web

# Run tests
dotnet test MedicalBooking.Tests

# Run application
dotnet run --project MedicalBooking.Web
```

### Manual Verification
1. **Seed data**: Verify 4 roles, admin user, 5 doctors, 3 clinics created
2. **Login flow**: Login as admin@medical.local / Admin@123
3. **Booking flow**: Register patient → Search doctor → Select slot → Payment → Confirm
4. **Concurrency**: Open 2 browser tabs → book same slot → verify only 1 succeeds
5. **Admin dashboard**: Verify KPIs, doctor verification, review management
6. **Doctor portal**: Verify schedule management, patient list, medical records
7. **Responsive**: Test on mobile viewport (375px width)
8. **SignalR**: Verify real-time slot updates across tabs
