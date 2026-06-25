using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị thông báo cho người dùng.
/// </summary>
public class NotificationViewModel
{
    /// <summary>
    /// Mã thông báo.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tiêu đề thông báo.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Nội dung thông báo.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Đường dẫn hành động khi nhấn vào thông báo.
    /// </summary>
    public string? ActionUrl { get; set; }

    /// <summary>
    /// Loại thông báo.
    /// </summary>
    public NotificationType Type { get; set; }

    /// <summary>
    /// Đã đọc hay chưa.
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// Ngày tạo thông báo.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Hiển thị thời gian tương đối (ví dụ: "5 phút trước").
    /// </summary>
    public string TimeAgo
    {
        get
        {
            var span = DateTime.UtcNow - CreatedAt;

            if (span.TotalSeconds < 60)
                return "Vừa xong";
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} phút trước";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} giờ trước";
            if (span.TotalDays < 30)
                return $"{(int)span.TotalDays} ngày trước";
            if (span.TotalDays < 365)
                return $"{(int)(span.TotalDays / 30)} tháng trước";

            return $"{(int)(span.TotalDays / 365)} năm trước";
        }
    }
}
