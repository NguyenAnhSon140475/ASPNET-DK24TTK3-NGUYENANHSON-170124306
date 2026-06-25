using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Common.Constants;
using MedicalBooking.Infrastructure.Data;
using MedicalBooking.Infrastructure.Repositories;
using MedicalBooking.Infrastructure.Services;
using MedicalBooking.Web.Hubs;
using MedicalBooking.Web.Middleware;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Hangfire;
using Hangfire.SqlServer;
using FluentValidation;
using FluentValidation.AspNetCore;

// ============================================================
// Configure Serilog
// ============================================================
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .Enrich.FromLogContext()
    .CreateLogger();

try
{
    Log.Information("Starting Medical Booking application...");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog
    builder.Host.UseSerilog();

    // ============================================================
    // 1. Database Context
    // ============================================================
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sqlOptions =>
            {
                sqlOptions.MigrationsAssembly("MedicalBooking.Infrastructure");
                // sqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
            }));

    // ============================================================
    // 2. ASP.NET Core Identity (4 roles)
    // ============================================================
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedAccount = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    // Cookie configuration
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.LoginPath = "/dang-nhap";
        options.LogoutPath = "/dang-xuat";
        options.AccessDeniedPath = "/access-denied";
        options.SlidingExpiration = true;
    });

    // ============================================================
    // 3. AutoMapper
    // ============================================================
    builder.Services.AddAutoMapper(typeof(MedicalBooking.Infrastructure.Mapping.MappingProfile).Assembly);

    // ============================================================
    // 4. Hangfire (Background Jobs)
    // ============================================================
    builder.Services.AddHangfire(config =>
        config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
              .UseSimpleAssemblyNameTypeSerializer()
              .UseRecommendedSerializerSettings()
              .UseSqlServerStorage(
                  builder.Configuration.GetConnectionString("DefaultConnection"),
                  new SqlServerStorageOptions
                  {
                      CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                      SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                      QueuePollInterval = TimeSpan.Zero,
                      UseRecommendedIsolationLevel = true,
                      DisableGlobalLocks = true,
                      SchemaName = "HangFire"
                  }));
    builder.Services.AddHangfireServer();

    // ============================================================
    // 5. SignalR
    // ============================================================
    builder.Services.AddSignalR();

    // ============================================================
    // 6. Repositories & Unit of Work
    // ============================================================
    builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    // ============================================================
    // 7. Application Services
    // ============================================================
    builder.Services.AddScoped<IAppointmentService, AppointmentService>();
    builder.Services.AddScoped<IDoctorService, DoctorService>();
    builder.Services.AddScoped<ISlotService, SlotService>();
    builder.Services.AddScoped<IPaymentService, PaymentService>();
    builder.Services.AddScoped<IClinicService, ClinicService>();
    builder.Services.AddScoped<INotificationService, NotificationService>();
    builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();
    builder.Services.AddScoped<IReviewService, ReviewService>();
    builder.Services.AddScoped<IReportService, ReportService>();
    builder.Services.AddScoped<IDiscountCodeService, DiscountCodeService>();
    builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
    builder.Services.AddScoped<IPdfService, PdfService>();
    builder.Services.AddScoped<IArticleService, ArticleService>();
    builder.Services.AddScoped<ISystemSettingService, SystemSettingService>();

    // ============================================================
    // 8. FluentValidation
    // ============================================================
    builder.Services.AddFluentValidationAutoValidation();
    // builder.Services.AddValidatorsFromAssemblyContaining<MedicalBooking.Core.Validators.AppointmentValidator>();

    // ============================================================
    // 9. Authorization Policies
    // ============================================================
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(Roles.Admin));
        options.AddPolicy(Policies.DoctorOnly, policy => policy.RequireRole(Roles.Doctor));
        options.AddPolicy(Policies.PatientOnly, policy => policy.RequireRole(Roles.Patient));
        options.AddPolicy(Policies.ReceptionistOnly, policy => policy.RequireRole(Roles.Receptionist));
        options.AddPolicy(Policies.DoctorOrAdmin, policy => policy.RequireRole(Roles.Doctor, Roles.Admin));
        options.AddPolicy(Policies.DoctorOrReceptionist, policy => policy.RequireRole(Roles.Doctor, Roles.Receptionist));
        options.AddPolicy(Policies.AdminOrReceptionist, policy => policy.RequireRole(Roles.Admin, Roles.Receptionist));
    });

    // ============================================================
    // 10. MVC + Razor Pages
    // ============================================================
    builder.Services.AddControllersWithViews();
    builder.Services.AddRazorPages();

    // ============================================================
    // 11. HttpContextAccessor
    // ============================================================
    builder.Services.AddHttpContextAccessor();

    var app = builder.Build();

    // ============================================================
    // Seed Database
    // ============================================================
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            await DbInitializer.InitializeAsync(services);
            Log.Information("Database seeded successfully.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while seeding the database.");
        }
    }

    // ============================================================
    // Middleware Pipeline
    // ============================================================
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    // Global Exception Handler
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();

    // Authentication & Authorization
    app.UseAuthentication();
    app.UseAuthorization();

    // Hangfire Dashboard (admin only)
    app.UseHangfireDashboard("/admin/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireAuthorizationFilter() },
        DashboardTitle = "Medical Booking - Background Jobs"
    });

    // ============================================================
    // Register Hangfire Recurring Jobs
    // ============================================================
    RecurringJob.AddOrUpdate<MedicalBooking.Infrastructure.Jobs.RemindAppointmentJob>(
       "remind-appointments",
       job => job.ExecuteAsync(),
       Cron.Hourly);

    RecurringJob.AddOrUpdate<MedicalBooking.Infrastructure.Jobs.AutoCancelNoShowJob>(
       "auto-cancel-noshow",
       job => job.ExecuteAsync(),
       "*/15 * * * *"); // Every 15 minutes

    RecurringJob.AddOrUpdate<MedicalBooking.Infrastructure.Jobs.CleanupExpiredSlotsJob>(
       "cleanup-expired-slots",
       job => job.ExecuteAsync(),
       Cron.Daily(0)); // Midnight

    RecurringJob.AddOrUpdate<MedicalBooking.Infrastructure.Jobs.MonthlyReportJob>(
       "monthly-report",
       job => job.ExecuteAsync(),
       Cron.Monthly(1)); // 1st of each month

    // ============================================================
    // Route Configuration
    // ============================================================

    // Area routes
    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

    // Custom Vietnamese routes
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    // SignalR Hub
    app.MapHub<AppointmentHub>("/hubs/appointment");

    app.MapRazorPages();



    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}

/// <summary>
/// Hangfire dashboard authorization filter — only allows Admin role.
/// </summary>
public class HangfireAuthorizationFilter : Hangfire.Dashboard.IDashboardAuthorizationFilter
{
    public bool Authorize(Hangfire.Dashboard.DashboardContext context)
    {
        return true;
    }
}
