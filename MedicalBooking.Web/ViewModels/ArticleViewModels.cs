using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MedicalBooking.Web.ViewModels;

/// <summary>
/// ViewModel hiển thị bài viết trong danh sách.
/// </summary>
public class ArticleListViewModel
{
    /// <summary>Mã bài viết.</summary>
    public int Id { get; set; }

    /// <summary>Tiêu đề bài viết.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Tóm tắt nội dung bài viết.</summary>
    public string? Summary { get; set; }

    /// <summary>Đường dẫn SEO.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Danh mục bài viết (Blog, News, DoctorTeam…).</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Đường dẫn ảnh đại diện.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Trạng thái xuất bản.</summary>
    public bool IsPublished { get; set; }

    /// <summary>Ngày tạo bài viết (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Tác giả bài viết.</summary>
    public string? Author { get; set; }
}

/// <summary>
/// ViewModel dùng cho form tạo / chỉnh sửa bài viết (Admin).
/// </summary>
public class ArticleFormViewModel
{
    /// <summary>Mã bài viết (0 khi tạo mới).</summary>
    public int Id { get; set; }

    /// <summary>Tiêu đề bài viết.</summary>
    [Required(ErrorMessage = "Tiêu đề không được để trống.")]
    [MaxLength(500, ErrorMessage = "Tiêu đề không được vượt quá 500 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Tóm tắt bài viết.</summary>
    [MaxLength(1000, ErrorMessage = "Tóm tắt không được vượt quá 1000 ký tự.")]
    [Display(Name = "Tóm tắt")]
    public string? Summary { get; set; }

    /// <summary>Nội dung đầy đủ bài viết (HTML).</summary>
    [Required(ErrorMessage = "Nội dung không được để trống.")]
    [Display(Name = "Nội dung")]
    public string Content { get; set; } = string.Empty;

    /// <summary>Danh mục bài viết.</summary>
    [Display(Name = "Danh mục")]
    public string Category { get; set; } = "Blog";

    /// <summary>Trạng thái xuất bản.</summary>
    [Display(Name = "Xuất bản")]
    public bool IsPublished { get; set; }

    /// <summary>File ảnh mới tải lên.</summary>
    [Display(Name = "Hình ảnh đại diện")]
    public IFormFile? ImageFile { get; set; }

    /// <summary>URL ảnh hiện tại (dùng khi chỉnh sửa).</summary>
    public string? ExistingImageUrl { get; set; }

    /// <summary>Tác giả bài viết.</summary>
    [MaxLength(200, ErrorMessage = "Tên tác giả không được vượt quá 200 ký tự.")]
    [Display(Name = "Tác giả")]
    public string? Author { get; set; }

    /// <summary>Thẻ từ khóa (phân cách bằng dấu phẩy).</summary>
    [MaxLength(500, ErrorMessage = "Tags không được vượt quá 500 ký tự.")]
    [Display(Name = "Tags")]
    public string? Tags { get; set; }
}

/// <summary>
/// ViewModel hiển thị chi tiết bài viết (trang Blog/Detail công khai).
/// </summary>
public class ArticleDetailViewModel
{
    /// <summary>Mã bài viết.</summary>
    public int Id { get; set; }

    /// <summary>Tiêu đề bài viết.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Tóm tắt bài viết.</summary>
    public string? Summary { get; set; }

    /// <summary>Nội dung đầy đủ (HTML).</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Danh mục bài viết.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Đường dẫn ảnh đại diện.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Ngày tạo bài viết (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Tác giả bài viết.</summary>
    public string? Author { get; set; }

    /// <summary>Thẻ từ khóa (phân cách bằng dấu phẩy).</summary>
    public string? Tags { get; set; }

    /// <summary>Lượt xem bài viết.</summary>
    public int ViewCount { get; set; }
}
