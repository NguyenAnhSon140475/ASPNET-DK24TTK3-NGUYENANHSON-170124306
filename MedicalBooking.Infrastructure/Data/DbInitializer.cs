using MedicalBooking.Common.Constants;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        try
        {
            // Run migrations
            if (context.Database.IsSqlServer())
            {
                await context.Database.EnsureCreatedAsync();
            }

            // Seed Roles
            await SeedRolesAsync(roleManager);

            // Seed Admin User
            await SeedAdminAsync(userManager);

            // Seed Receptionist User
            await SeedReceptionistAsync(userManager);

            // Seed Clinics
            await SeedClinicsAsync(context);
            
            // Seed Demo Doctors
            await SeedDoctorsAsync(userManager, context);

            // Seed System Settings
            await SeedSystemSettingsAsync(context);

            // Seed Articles (CMS)
            await SeedArticlesAsync(context);
            
            logger.LogInformation("Database initialization completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initializing the database.");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { Roles.Admin, Roles.Doctor, Roles.Patient, Roles.Receptionist };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
    {
        if (await userManager.FindByEmailAsync("admin@medicalbooking.com") == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin@medicalbooking.com",
                Email = "admin@medicalbooking.com",
                FullName = "System Administrator",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roles.Admin);
            }
        }
    }

    private static async Task SeedReceptionistAsync(UserManager<ApplicationUser> userManager)
    {
        if (await userManager.FindByEmailAsync("receptionist@medicalbooking.com") == null)
        {
            var recepUser = new ApplicationUser
            {
                UserName = "receptionist@medicalbooking.com",
                Email = "receptionist@medicalbooking.com",
                FullName = "Lễ tân Phòng khám",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(recepUser, "Recep@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(recepUser, Roles.Receptionist);
            }
        }
    }

    private static async Task SeedClinicsAsync(ApplicationDbContext context)
    {
        if (!await context.Clinics.AnyAsync())
        {
            var clinics = new List<Clinic>
            {
                new Clinic
                {
                    Name = "Phòng khám Đa khoa Quốc tế Hà Nội",
                    Address = "152 Xã Đàn",
                    District = "Đống Đa",
                    City = "Hà Nội",
                    Latitude = 21.0152m,
                    Longitude = 105.8344m,
                    PhoneNumber = "02431234567",
                    Email = "contact@phongkhamquocte.hn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Clinic
                {
                    Name = "Phòng khám Chuyên khoa Nhi Sài Gòn",
                    Address = "45 Nguyễn Thị Minh Khai",
                    District = "Quận 1",
                    City = "Hồ Chí Minh",
                    Latitude = 10.7816m,
                    Longitude = 106.6998m,
                    PhoneNumber = "02831234567",
                    Email = "contact@nhikhoasg.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.Clinics.AddRangeAsync(clinics);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedDoctorsAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        var clinic1 = await context.Clinics.FirstOrDefaultAsync();
        if (clinic1 == null) return;
        var clinic2 = await context.Clinics.Skip(1).FirstOrDefaultAsync() ?? clinic1;

        // List of all doctors to seed
        var doctorsData = new[]
        {
            new {
                Email = "doctor1@medicalbooking.com",  FullName = "BS. Nguyễn Văn A",
                License = "CCHN-12345", Spec = "Tim Mạch", Edu = "Đại học Y Hà Nội",
                Bio = "Chuyên gia 15 năm kinh nghiệm trong lĩnh vực nội tim mạch, huyết áp và rối loạn nhịp tim.",
                Fee = 500000m, FeeMin = 20000m, Exp = 15,
                Diseases = "Cao huyết áp, Đau thắt ngực, Suy tim, Rối loạn nhịp tim, Xơ vữa động mạch",
                ClinicId = 0 // index into clinics array
            },
            new {
                Email = "doctor2@medicalbooking.com", FullName = "ThS. BS. Trần Thị B",
                License = "CCHN-23456", Spec = "Thần Kinh", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Bác sĩ chuyên khoa Thần kinh với 12 năm kinh nghiệm điều trị đau đầu, đột quỵ, động kinh.",
                Fee = 450000m, FeeMin = 18000m, Exp = 12,
                Diseases = "Đau đầu, Đau nửa đầu, Đột quỵ, Động kinh, Parkinson, Mất ngủ, Chóng mặt",
                ClinicId = 1
            },
            new {
                Email = "doctor3@medicalbooking.com", FullName = "BS. CKII. Lê Văn C",
                License = "CCHN-34567", Spec = "Nhi Khoa", Edu = "Đại học Y Hà Nội",
                Bio = "Chuyên gia Nhi khoa hàng đầu với 20 năm kinh nghiệm chăm sóc sức khỏe trẻ em từ sơ sinh đến 15 tuổi.",
                Fee = 400000m, FeeMin = 15000m, Exp = 20,
                Diseases = "Sốt xuất huyết, Viêm phổi trẻ em, Suy dinh dưỡng, Dị ứng thực phẩm, Hen suyễn trẻ em",
                ClinicId = 1
            },
            new {
                Email = "doctor4@medicalbooking.com", FullName = "TS. BS. Phạm Thị D",
                License = "CCHN-45678", Spec = "Tiêu Hóa", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Chuyên gia nội soi tiêu hóa 18 năm kinh nghiệm, chuyên điều trị các bệnh lý dạ dày, đại tràng.",
                Fee = 480000m, FeeMin = 19000m, Exp = 18,
                Diseases = "Đau dạ dày, Viêm loét dạ dày, Trào ngược dạ dày, Viêm đại tràng, Polyp đại tràng",
                ClinicId = 0
            },
            new {
                Email = "doctor5@medicalbooking.com", FullName = "PGS. TS. Hoàng Minh E",
                License = "CCHN-56789", Spec = "Nội Tiết", Edu = "Đại học Y Hà Nội",
                Bio = "Giáo sư đầu ngành Nội tiết với 22 năm kinh nghiệm điều trị tiểu đường, tuyến giáp và các rối loạn nội tiết.",
                Fee = 600000m, FeeMin = 25000m, Exp = 22,
                Diseases = "Tiểu đường type 1, Tiểu đường type 2, Tuyến giáp, Béo phì, Loãng xương, Rối loạn chuyển hóa",
                ClinicId = 0
            },
            new {
                Email = "doctor6@medicalbooking.com", FullName = "BS. CKI. Nguyễn Thị F",
                License = "CCHN-67890", Spec = "Da Liễu", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Bác sĩ Da liễu 10 năm kinh nghiệm, chuyên điều trị mụn, viêm da và các bệnh da mãn tính.",
                Fee = 350000m, FeeMin = 14000m, Exp = 10,
                Diseases = "Mụn trứng cá, Viêm da cơ địa, Vảy nến, Nấm da, Dị ứng da, Rụng tóc, Bạch biến",
                ClinicId = 1
            },
            new {
                Email = "doctor7@medicalbooking.com", FullName = "ThS. BS. Trần Văn G",
                License = "CCHN-78901", Spec = "Cơ Xương Khớp", Edu = "Đại học Y Hà Nội",
                Bio = "Chuyên gia Cơ xương khớp 14 năm kinh nghiệm điều trị đau lưng, thoái hóa khớp và viêm khớp.",
                Fee = 420000m, FeeMin = 17000m, Exp = 14,
                Diseases = "Đau lưng, Thoái hóa cột sống, Viêm khớp dạng thấp, Gout, Đau khớp gối, Thoát vị đĩa đệm",
                ClinicId = 0
            },
            new {
                Email = "doctor8@medicalbooking.com", FullName = "BS. CKII. Lê Thị H",
                License = "CCHN-89012", Spec = "Phụ Sản", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Chuyên gia Sản phụ khoa 17 năm, chuyên về thai sản, phụ khoa và sinh sản hỗ trợ.",
                Fee = 500000m, FeeMin = 20000m, Exp = 17,
                Diseases = "Khám thai, Đau bụng kinh, U xơ tử cung, Buồng trứng đa nang, Viêm phụ khoa",
                ClinicId = 1
            },
            new {
                Email = "doctor9@medicalbooking.com", FullName = "TS. BS. Phạm Văn I",
                License = "CCHN-90123", Spec = "Mắt", Edu = "Đại học Y Hà Nội",
                Bio = "Bác sĩ chuyên khoa Mắt 13 năm kinh nghiệm, chuyên phẫu thuật và điều trị các bệnh mắt phức tạp.",
                Fee = 380000m, FeeMin = 15000m, Exp = 13,
                Diseases = "Cận thị, Viễn thị, Loạn thị, Đục thủy tinh thể, Tăng nhãn áp, Khô mắt",
                ClinicId = 0
            },
            new {
                Email = "doctor10@medicalbooking.com", FullName = "BS. CKI. Hoàng Thị K",
                License = "CCHN-01234", Spec = "Tai Mũi Họng", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Chuyên gia Tai Mũi Họng 11 năm, chuyên điều trị viêm xoang, viêm họng và các bệnh TMH.",
                Fee = 360000m, FeeMin = 14000m, Exp = 11,
                Diseases = "Viêm xoang, Viêm họng, Viêm amidan, Ù tai, Ngủ ngáy, Polyp mũi, Dị ứng mũi",
                ClinicId = 1
            },
            new {
                Email = "doctor11@medicalbooking.com", FullName = "ThS. BS. Nguyễn Văn L",
                License = "CCHN-11234", Spec = "Hô Hấp", Edu = "Đại học Y Hà Nội",
                Bio = "Bác sĩ Hô hấp 16 năm kinh nghiệm điều trị hen suyễn, COPD và các bệnh phổi mãn tính.",
                Fee = 430000m, FeeMin = 17000m, Exp = 16,
                Diseases = "Hen suyễn, COPD, Viêm phổi, Ho mãn tính, Khó thở, Lao phổi, Ung thư phổi tầm soát",
                ClinicId = 0
            },
            new {
                Email = "doctor12@medicalbooking.com", FullName = "BS. CKII. Trần Thị M",
                License = "CCHN-12340", Spec = "Tâm Thần", Edu = "Đại học Y Dược TP.HCM",
                Bio = "Bác sĩ Tâm thần 9 năm kinh nghiệm điều trị trầm cảm, lo âu và các rối loạn tâm thần.",
                Fee = 500000m, FeeMin = 20000m, Exp = 9,
                Diseases = "Trầm cảm, Lo âu, Mất ngủ, Rối loạn lưỡng cực, Stress, Ám ảnh cưỡng chế",
                ClinicId = 1
            },
        };

        var clinics = new[] { clinic1, clinic2 };
        var tomorrow = DateTime.UtcNow.Date.AddDays(1);

        foreach (var d in doctorsData)
        {
            if (await userManager.FindByEmailAsync(d.Email) != null) continue;

            var user = new ApplicationUser
            {
                UserName = d.Email,
                Email = d.Email,
                FullName = d.FullName,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            if (!(await userManager.CreateAsync(user, "Doctor@123")).Succeeded) continue;
            await userManager.AddToRoleAsync(user, Roles.Doctor);

            var profile = new DoctorProfile
            {
                UserId = user.Id,
                LicenseNumber = d.License,
                Specialization = d.Spec,
                Education = d.Edu,
                Biography = d.Bio,
                ConsultationFee = d.Fee,
                ConsultationFeePerMinute = d.FeeMin,
                YearsOfExperience = d.Exp,
                TreatedDiseases = d.Diseases,
                IsVerified = true,
                CreatedAt = DateTime.UtcNow
            };
            await context.DoctorProfiles.AddAsync(profile);
            await context.SaveChangesAsync();

            var chosenClinic = clinics[d.ClinicId];
            await context.DoctorClinics.AddAsync(new DoctorClinic
            {
                DoctorProfileId = profile.Id,
                ClinicId = chosenClinic.Id,
                IsActive = true
            });

            // Schedule for tomorrow
            var schedule = new DoctorSchedule
            {
                DoctorProfileId = profile.Id,
                ScheduleDate = tomorrow,
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(17, 0, 0),
                SlotDurationMinutes = 60,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            await context.DoctorSchedules.AddAsync(schedule);
            await context.SaveChangesAsync();

            // Generate time slots
            var cur = schedule.StartTime;
            var dur = TimeSpan.FromMinutes(60);
            while (cur + dur <= schedule.EndTime)
            {
                await context.TimeSlots.AddAsync(new TimeSlot
                {
                    DoctorScheduleId = schedule.Id,
                    SlotDateTime = tomorrow.Add(cur),
                    DurationMinutes = 60,
                    MaxPatients = 1,
                    CurrentPatients = 0,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                });
                cur += dur;
            }
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedSystemSettingsAsync(ApplicationDbContext context)
    {
        if (!await context.SystemSettings.AnyAsync(s => s.Key == "About_Title"))
        {
            var settings = new List<SystemSetting>
            {
                new SystemSetting { Key = "About_Title", Value = "Về Medical Booking", Description = "Tiêu đề trang giới thiệu" },
                new SystemSetting { Key = "About_Summary", Value = "Với sứ mệnh mang lại sức khỏe và hạnh phúc cho mọi gia đình, Medical Booking tự hào là nền tảng y tế số hàng đầu tại Việt Nam. Chúng tôi kết nối hàng triệu bệnh nhân với mạng lưới bác sĩ chuyên khoa giỏi, các bệnh viện và phòng khám uy tín trên toàn quốc. Đặt lịch nhanh chóng, tiện lợi và an toàn tuyệt đối.", Description = "Mô tả ngắn giới thiệu trang" },
                new SystemSetting { Key = "About_Image1", Value = "https://images.unsplash.com/photo-1551076805-e18690c5e53b?w=800&q=80", Description = "Hình ảnh giới thiệu 1 (Dọc)" },
                new SystemSetting { Key = "About_Image2", Value = "https://images.unsplash.com/photo-1581594693702-fbdc51b2763b?w=800&q=80", Description = "Hình ảnh giới thiệu 2 (Ngang)" },
                new SystemSetting { Key = "About_Image3", Value = "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=800&q=80", Description = "Hình ảnh giới thiệu 3 (Ngang)" },
                new SystemSetting { Key = "Contact_Address", Value = "Tòa nhà Bitexco, Số 2 Hải Triều, Quận 1, TP. HCM", Description = "Địa chỉ liên hệ" },
                new SystemSetting { Key = "Contact_Phone", Value = "1900 6868", Description = "Số điện thoại hotline" },
                new SystemSetting { Key = "Contact_Email", Value = "support@medicalbooking.vn", Description = "Email hỗ trợ" }
            };

            await context.SystemSettings.AddRangeAsync(settings);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedArticlesAsync(ApplicationDbContext context)
    {
        if (!await context.Articles.AnyAsync())
        {
            var articles = new List<Article>
            {
                // Specialties
                new Article { 
                    Title = "Tim Mạch", Slug = "chuyen-khoa-tim-mach", Category = "Specialty", 
                    Summary = "Khám và điều trị chuyên sâu các bệnh lý về tim mạch, huyết áp, mạch máu.", 
                    Content = "Nội dung chi tiết chuyên khoa Tim Mạch...", 
                    ImageUrl = "https://images.unsplash.com/photo-1628348068343-c6a848d2b6dd?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "Thần Kinh", Slug = "chuyen-khoa-than-kinh", Category = "Specialty", 
                    Summary = "Điều trị rối loạn giấc ngủ, đau đầu, sa sút trí tuệ và các bệnh lý thần kinh khác.", 
                    Content = "Nội dung chi tiết chuyên khoa Thần Kinh...", 
                    ImageUrl = "https://images.unsplash.com/photo-1559757175-5700dde675bc?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "Nhi Khoa", Slug = "chuyen-khoa-nhi-khoa", Category = "Specialty", 
                    Summary = "Chăm sóc sức khỏe toàn diện cho trẻ sơ sinh và trẻ nhỏ với các bác sĩ tận tâm.", 
                    Content = "Nội dung chi tiết chuyên khoa Nhi Khoa...", 
                    ImageUrl = "https://images.unsplash.com/photo-1584515933487-779824d29309?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "Tiêu Hóa", Slug = "chuyen-khoa-tieu-hoa", Category = "Specialty", 
                    Summary = "Tầm soát, chẩn đoán và điều trị bệnh lý dạ dày, đại tràng, gan mật.", 
                    Content = "Nội dung chi tiết chuyên khoa Tiêu Hóa...", 
                    ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },

                // Doctor Team
                new Article { 
                    Title = "PGS. TS. Nguyễn Văn A", Slug = "pgs-ts-nguyen-van-a", Category = "DoctorTeam", 
                    Summary = "Chuyên khoa Tim Mạch - 25 năm kinh nghiệm. Trưởng khoa Tim mạch Bệnh viện Chợ Rẫy.", 
                    Content = "Tiểu sử chi tiết bác sĩ Nguyễn Văn A...", 
                    ImageUrl = "https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "ThS. BS. Trần Thị B", Slug = "ths-bs-tran-thi-b", Category = "DoctorTeam", 
                    Summary = "Chuyên khoa Thần Kinh - 15 năm kinh nghiệm. Từng tu nghiệp tại Pháp.", 
                    Content = "Tiểu sử chi tiết bác sĩ Trần Thị B...", 
                    ImageUrl = "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "BS. CKII. Lê Văn C", Slug = "bs-ckii-le-van-c", Category = "DoctorTeam", 
                    Summary = "Chuyên khoa Nhi Khoa - 20 năm kinh nghiệm. Chuyên gia nhi khoa hàng đầu.", 
                    Content = "Tiểu sử chi tiết bác sĩ Lê Văn C...", 
                    ImageUrl = "https://images.unsplash.com/photo-1537368910025-700350fe46c7?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },
                new Article { 
                    Title = "TS. BS. Phạm Thị D", Slug = "ts-bs-pham-thi-d", Category = "DoctorTeam", 
                    Summary = "Chuyên khoa Tiêu Hóa - 18 năm kinh nghiệm. Chuyên gia nội soi tiêu hóa.", 
                    Content = "Tiểu sử chi tiết bác sĩ Phạm Thị D...", 
                    ImageUrl = "https://images.unsplash.com/photo-1594824436998-058a2311680d?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                },

                // News
                new Article { 
                    Title = "7 Cách Phòng Chống Bệnh Tim Mạch Hiệu Quả", Slug = "7-cach-phong-chong-benh-tim-mach", Category = "News", 
                    Summary = "Bệnh tim mạch là một trong những nguyên nhân hàng đầu gây tử vong. Khám phá 7 thói quen sinh hoạt giúp bạn bảo vệ trái tim khỏe mạnh.", 
                    Content = "Nội dung chi tiết bài viết...", 
                    ImageUrl = "https://images.unsplash.com/photo-1505576399279-565b52d4ac71?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow.AddDays(-2) 
                },
                new Article { 
                    Title = "Tầm Quan Trọng Của Việc Khám Sức Khỏe Định Kỳ", Slug = "tam-quan-trong-kham-suc-khoe-dinh-ky", Category = "News", 
                    Summary = "Khám sức khỏe định kỳ giúp phát hiện sớm các nguy cơ tiềm ẩn, tiết kiệm chi phí điều trị và bảo vệ sức khỏe dài lâu.", 
                    Content = "Nội dung chi tiết bài viết...", 
                    ImageUrl = "https://images.unsplash.com/photo-1504439468489-c8920d786a2b?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow.AddDays(-5) 
                },
                new Article { 
                    Title = "Bước Tiến Mới Trong Chẩn Đoán Bệnh Tiêu Hóa", Slug = "buoc-tien-moi-trong-chan-doan-benh-tieu-hoa", Category = "News", 
                    Summary = "Ứng dụng công nghệ AI và nội soi thế hệ mới giúp tăng độ chính xác trong việc tầm soát ung thư đường tiêu hóa.", 
                    Content = "Nội dung chi tiết bài viết...", 
                    ImageUrl = "https://images.unsplash.com/photo-1581056771107-24ca5f033842?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow.AddDays(-10) 
                },

                // About Us
                new Article { 
                    Title = "Hành Trình Kiến Tạo Nền Tảng Y Tế Số Medical Booking", Slug = "hanh-trinh-medical-booking", Category = "AboutUs", 
                    Summary = "Chúng tôi tự hào kết nối hàng triệu bệnh nhân với các dịch vụ y tế chất lượng cao, đem lại trải nghiệm chăm sóc sức khỏe tốt nhất.", 
                    Content = "<p>Medical Booking ra đời với mục tiêu số hóa ngành y tế, giúp mọi người có thể tiếp cận bác sĩ giỏi mọi lúc mọi nơi...</p>", 
                    ImageUrl = "https://images.unsplash.com/photo-1538108149393-cebb5f159937?w=600&q=80", 
                    IsPublished = true, CreatedAt = DateTime.UtcNow 
                }
            };

            await context.Articles.AddRangeAsync(articles);
            await context.SaveChangesAsync();
        }
    }
}
