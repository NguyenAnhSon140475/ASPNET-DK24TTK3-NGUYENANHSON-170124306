using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Bài viết trên website: blog, tin tức, giới thiệu dịch vụ, đội ngũ bác sĩ.
/// </summary>
public class Article
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tiêu đề bài viết.
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = null!;

    /// <summary>
    /// Nội dung đầy đủ bài viết (HTML).
    /// </summary>
    [Required]
    public string Content { get; set; } = null!;

    /// <summary>
    /// Đường dẫn thân thiện SEO.
    /// </summary>
    [Required]
    [MaxLength(350)]
    public string Slug { get; set; } = null!;

    /// <summary>
    /// URL hình ảnh đại diện bài viết.
    /// </summary>
    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Danh mục bài viết (Blog, DoctorTeam, News, Service).
    /// </summary>
    [MaxLength(50)]
    public string Category { get; set; } = "Blog";

    /// <summary>
    /// Trạng thái xuất bản.
    /// </summary>
    public bool IsPublished { get; set; } = false;

    /// <summary>
    /// Tóm tắt ngắn của bài viết (hiển thị ở danh sách).
    /// </summary>
    [MaxLength(500)]
    public string? Summary { get; set; }

    /// <summary>
    /// Tên tác giả bài viết.
    /// </summary>
    [MaxLength(200)]
    public string? Author { get; set; }

    /// <summary>
    /// Nhãn / tags của bài viết (comma-separated).
    /// </summary>
    [MaxLength(500)]
    public string? Tags { get; set; }

    /// <summary>
    /// Số lượt xem bài viết.
    /// </summary>
    public int ViewCount { get; set; } = 0;


    /// <summary>
    /// Thời điểm tạo bài viết (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
