namespace MedicalBooking.Web.ViewModels;

public class HomeViewModel
{
    public IEnumerable<ArticleListViewModel> Specialties { get; set; } = new List<ArticleListViewModel>();
    public IEnumerable<ArticleListViewModel> DoctorTeam { get; set; } = new List<ArticleListViewModel>();
    public IEnumerable<ArticleListViewModel> News { get; set; } = new List<ArticleListViewModel>();
    
    // Config values for About Us
    public string AboutUsTitle { get; set; } = string.Empty;
    public string AboutUsSummary { get; set; } = string.Empty;
    public string AboutUsImage1 { get; set; } = string.Empty;
    public string AboutUsImage2 { get; set; } = string.Empty;
    public string AboutUsImage3 { get; set; } = string.Empty;
}
