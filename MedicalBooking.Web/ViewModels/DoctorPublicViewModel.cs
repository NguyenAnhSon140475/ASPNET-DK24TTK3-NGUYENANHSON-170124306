namespace MedicalBooking.Web.ViewModels;

/// <summary>
/// ViewModel dùng cho trang công khai "Đội ngũ bác sĩ".
/// </summary>
public class DoctorPublicViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public string? Biography { get; set; }
    public string? AvatarUrl { get; set; }
    public int YearsOfExperience { get; set; }
    public decimal ConsultationFee { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public string? Education { get; set; }
    public string? ClinicName { get; set; }
}

/// <summary>
/// ViewModel dùng cho trang "Chuyên khoa" — mỗi item là 1 chuyên khoa.
/// </summary>
public class SpecialtyViewModel
{
    public string Name { get; set; } = "";
    public int DoctorCount { get; set; }
    public string? ImageUrl { get; set; }
    public List<DoctorPublicViewModel> Doctors { get; set; } = new();
}
