using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IArticleService _articleService;
        private readonly ISystemSettingService _settingService;
        private readonly IDoctorService _doctorService;

        // Map bệnh/triệu chứng → chuyên khoa bác sĩ (khớp với tên trong DB)
        private static readonly Dictionary<string, string> DiseaseToSpecialtyMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // Tim mạch
            { "tim", "Tim Mạch" }, { "tim mạch", "Tim Mạch" }, { "huyết áp", "Tim Mạch" },
            { "cao huyết áp", "Tim Mạch" }, { "nhịp tim", "Tim Mạch" }, { "đau ngực", "Tim Mạch" },
            { "suy tim", "Tim Mạch" }, { "xơ vữa", "Tim Mạch" },
            // Nội tiết
            { "tiểu đường", "Nội Tiết" }, { "tuyến giáp", "Nội Tiết" }, { "đái tháo đường", "Nội Tiết" },
            { "béo phì", "Nội Tiết" }, { "rối loạn chuyển hóa", "Nội Tiết" }, { "loãng xương", "Nội Tiết" },
            { "insulin", "Nội Tiết" }, { "hormone", "Nội Tiết" },
            // Cơ xương khớp
            { "xương khớp", "Cơ Xương Khớp" }, { "thoái hóa khớp", "Cơ Xương Khớp" },
            { "đau lưng", "Cơ Xương Khớp" }, { "viêm khớp", "Cơ Xương Khớp" },
            { "gout", "Cơ Xương Khớp" }, { "thoát vị", "Cơ Xương Khớp" },
            { "đau khớp", "Cơ Xương Khớp" }, { "đau cổ", "Cơ Xương Khớp" },
            // Thần kinh
            { "thần kinh", "Thần Kinh" }, { "đau đầu", "Thần Kinh" }, { "mất ngủ", "Thần Kinh" },
            { "chóng mặt", "Thần Kinh" }, { "đột quỵ", "Thần Kinh" }, { "parkinson", "Thần Kinh" },
            { "động kinh", "Thần Kinh" }, { "đau nửa đầu", "Thần Kinh" }, { "tê tay", "Thần Kinh" },
            // Hô hấp
            { "hô hấp", "Hô Hấp" }, { "phổi", "Hô Hấp" }, { "hen suyễn", "Hô Hấp" },
            { "viêm phổi", "Hô Hấp" }, { "lao phổi", "Hô Hấp" }, { "covid", "Hô Hấp" },
            { "ho mãn tính", "Hô Hấp" }, { "khó thở", "Hô Hấp" }, { "copd", "Hô Hấp" },
            // Tiêu hóa
            { "dạ dày", "Tiêu Hóa" }, { "tiêu hóa", "Tiêu Hóa" }, { "viêm đại tràng", "Tiêu Hóa" },
            { "trào ngược", "Tiêu Hóa" }, { "đau bụng", "Tiêu Hóa" }, { "polyp", "Tiêu Hóa" },
            { "viêm loét dạ dày", "Tiêu Hóa" }, { "táo bón", "Tiêu Hóa" }, { "tiêu chảy", "Tiêu Hóa" },
            // Da liễu
            { "da liễu", "Da Liễu" }, { "mụn", "Da Liễu" }, { "viêm da", "Da Liễu" },
            { "dị ứng da", "Da Liễu" }, { "vẩy nến", "Da Liễu" }, { "vảy nến", "Da Liễu" },
            { "nấm da", "Da Liễu" }, { "rụng tóc", "Da Liễu" }, { "bạch biến", "Da Liễu" },
            { "mề đay", "Da Liễu" }, { "eczema", "Da Liễu" },
            // Mắt
            { "mắt", "Mắt" }, { "nhãn khoa", "Mắt" }, { "cận thị", "Mắt" },
            { "đục thủy tinh thể", "Mắt" }, { "tăng nhãn áp", "Mắt" }, { "viễn thị", "Mắt" },
            { "loạn thị", "Mắt" }, { "khô mắt", "Mắt" },
            // Tai Mũi Họng
            { "tai mũi họng", "Tai Mũi Họng" }, { "tai", "Tai Mũi Họng" }, { "viêm mũi", "Tai Mũi Họng" },
            { "viêm họng", "Tai Mũi Họng" }, { "viêm amidan", "Tai Mũi Họng" }, { "viêm xoang", "Tai Mũi Họng" },
            { "ù tai", "Tai Mũi Họng" }, { "polyp mũi", "Tai Mũi Họng" }, { "ngủ ngáy", "Tai Mũi Họng" },
            { "họng", "Tai Mũi Họng" }, { "mũi", "Tai Mũi Họng" },
            // Phụ sản
            { "phụ khoa", "Phụ Sản" }, { "thai", "Phụ Sản" }, { "kinh nguyệt", "Phụ Sản" },
            { "buồng trứng", "Phụ Sản" }, { "mang thai", "Phụ Sản" }, { "u xơ tử cung", "Phụ Sản" },
            { "đau bụng kinh", "Phụ Sản" }, { "phụ nữ", "Phụ Sản" },
            // Nhi khoa
            { "trẻ em", "Nhi Khoa" }, { "nhi khoa", "Nhi Khoa" }, { "trẻ sơ sinh", "Nhi Khoa" },
            { "sốt xuất huyết", "Nhi Khoa" }, { "trẻ nhỏ", "Nhi Khoa" },
            // Tâm thần
            { "tâm thần", "Tâm Thần" }, { "trầm cảm", "Tâm Thần" }, { "lo âu", "Tâm Thần" },
            { "stress", "Tâm Thần" }, { "rối loạn tâm thần", "Tâm Thần" }, { "ám ảnh", "Tâm Thần" },
            { "lưỡng cực", "Tâm Thần" }, { "tâm lý", "Tâm Thần" },
            // Ung thư
            { "ung thư", "Ung bướu" }, { "khối u", "Ung bướu" }, { "ung bướu", "Ung bướu" },
            // Thận - Tiết niệu
            { "thận", "Thận - Tiết niệu" }, { "sỏi thận", "Thận - Tiết niệu" },
            { "tiết niệu", "Thận - Tiết niệu" }, { "tiểu buốt", "Thận - Tiết niệu" },
        };


        public HomeController(ILogger<HomeController> logger, IArticleService articleService, ISystemSettingService settingService, IDoctorService doctorService)
        {
            _logger = logger;
            _articleService = articleService;
            _settingService = settingService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleService.GetPublishedArticlesAsync();
            var settings = await _settingService.GetAllAsync();
            
            ViewBag.Specialties = await _doctorService.GetSpecializationsAsync();

            var viewModel = new HomeViewModel
            {
                // Get top 4 specialties
                Specialties = articles.Where(a => a.Category == "Specialty").Take(4).Select(a => new ArticleListViewModel
                {
                    Id = a.Id, Title = a.Title, Summary = a.Summary, Slug = a.Slug, ImageUrl = a.ImageUrl, Category = a.Category
                }),
                // Get top 4 doctors
                DoctorTeam = articles.Where(a => a.Category == "DoctorTeam").Take(4).Select(a => new ArticleListViewModel
                {
                    Id = a.Id, Title = a.Title, Summary = a.Summary, Slug = a.Slug, ImageUrl = a.ImageUrl, Category = a.Category
                }),
                // Get top 3 news
                News = articles.Where(a => a.Category == "News").OrderByDescending(a => a.CreatedAt).Take(3).Select(a => new ArticleListViewModel
                {
                    Id = a.Id, Title = a.Title, Summary = a.Summary, Slug = a.Slug, ImageUrl = a.ImageUrl, Category = a.Category, CreatedAt = a.CreatedAt
                }),
                
                // Get settings for About Us
                AboutUsTitle = settings.FirstOrDefault(s => s.Key == "About_Title")?.Value ?? "Về Chúng Tôi",
                AboutUsSummary = settings.FirstOrDefault(s => s.Key == "About_Summary")?.Value ?? "Sứ mệnh của chúng tôi là mang đến dịch vụ chăm sóc sức khỏe tốt nhất.",
                AboutUsImage1 = settings.FirstOrDefault(s => s.Key == "About_Image1")?.Value ?? "https://images.unsplash.com/photo-1551076805-e18690c5e53b?w=600",
                AboutUsImage2 = settings.FirstOrDefault(s => s.Key == "About_Image2")?.Value ?? "https://images.unsplash.com/photo-1581594693702-fbdc51b2763b?w=600",
                AboutUsImage3 = settings.FirstOrDefault(s => s.Key == "About_Image3")?.Value ?? "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=600"
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> SearchDoctor(string? keyword, string? specialty, int page = 1)
        {
            const int pageSize = 12;

            // Map bệnh/triệu chứng sang chuyên khoa
            string? mappedSpecialty = specialty;
            string? detectedDisease = null;

            if (!string.IsNullOrWhiteSpace(keyword) && string.IsNullOrWhiteSpace(specialty))
            {
                var kwLower = keyword.ToLower().Trim();
                foreach (var kv in DiseaseToSpecialtyMap)
                {
                    if (kwLower.Contains(kv.Key.ToLower()))
                    {
                        mappedSpecialty = kv.Value;
                        detectedDisease = kv.Key;
                        break;
                    }
                }
            }

            var doctors = await _doctorService.SearchDoctorsAsync(keyword, mappedSpecialty, null, null, page, pageSize);
            
            ViewBag.Keyword = keyword;
            ViewBag.Specialty = specialty;
            ViewBag.MappedSpecialty = mappedSpecialty;
            ViewBag.DetectedDisease = detectedDisease;
            ViewBag.Specialties = await _doctorService.GetSpecializationsAsync();
            return View(doctors);
        }

        /// <summary>
        /// API endpoint trả về gợi ý chuyên khoa khi nhập từ khóa bệnh
        /// </summary>
        [HttpGet]
        public IActionResult GetSpecialtySuggestion(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Json(new { specialty = (string?)null });

            var kwLower = keyword.ToLower().Trim();
            foreach (var kv in DiseaseToSpecialtyMap)
            {
                if (kwLower.Contains(kv.Key.ToLower()))
                    return Json(new { specialty = kv.Value, disease = kv.Key });
            }

            return Json(new { specialty = (string?)null });
        }

        /// <summary>
        /// API endpoint trả về danh sách bác sĩ phù hợp khi nhập triệu chứng (dùng cho autocomplete)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDoctorSuggestions(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 2)
                return Json(new { specialty = (string?)null, doctors = Array.Empty<object>() });

            var kwLower = keyword.ToLower().Trim();

            // Detect specialty from symptom/disease keyword
            string? detectedSpecialty = null;
            string? detectedDisease = null;
            foreach (var kv in DiseaseToSpecialtyMap)
            {
                if (kwLower.Contains(kv.Key.ToLower()))
                {
                    detectedSpecialty = kv.Value;
                    detectedDisease = kv.Key;
                    break;
                }
            }

            // Search doctors: if symptom detected → by specialty, else by keyword
            var doctors = await _doctorService.SearchDoctorsAsync(
                keyword: string.IsNullOrEmpty(detectedSpecialty) ? keyword : null,
                specialization: detectedSpecialty,
                city: null,
                maxFee: null,
                page: 1,
                pageSize: 5
            );

            // Fallback: if no doctors found by specialty, search by keyword across all specialties
            if (!doctors.Any() && !string.IsNullOrEmpty(detectedSpecialty))
            {
                doctors = await _doctorService.SearchDoctorsAsync(
                    keyword: keyword,
                    specialization: null,
                    city: null,
                    maxFee: null,
                    page: 1,
                    pageSize: 5
                );
                // If still empty, return all doctors as suggestions
                if (!doctors.Any())
                {
                    doctors = await _doctorService.SearchDoctorsAsync(
                        keyword: null,
                        specialization: null,
                        city: null,
                        maxFee: null,
                        page: 1,
                        pageSize: 5
                    );
                }
            }

            var result = doctors.Select(d => new
            {
                id = d.Id,
                fullName = d.FullName,
                specialization = d.Specialization,
                avatarUrl = d.AvatarUrl,
                clinicName = d.ClinicName,
                yearsOfExperience = d.YearsOfExperience,
                consultationFee = d.ConsultationFee,
                averageRating = d.AverageRating,
                bookUrl = $"/Appointment/Book?doctorId={d.Id}"
            }).ToList();

            return Json(new
            {
                specialty = detectedSpecialty,
                disease = detectedDisease,
                doctors = result,
                searchUrl = string.IsNullOrEmpty(detectedSpecialty)
                    ? $"/Home/SearchDoctor?keyword={Uri.EscapeDataString(keyword)}"
                    : $"/Home/SearchDoctor?keyword={Uri.EscapeDataString(keyword)}"
            });
        }
    }
}
