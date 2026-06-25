using MedicalBooking.Core.Enums;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý thông báo đa kênh (Email, SMS, SignalR).
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Gửi email thông báo.
    /// </summary>
    /// <param name="toEmail">Địa chỉ email người nhận.</param>
    /// <param name="subject">Tiêu đề email.</param>
    /// <param name="body">Nội dung email (HTML).</param>
    Task SendEmailAsync(string toEmail, string subject, string body);

    /// <summary>
    /// Gửi tin nhắn SMS.
    /// </summary>
    /// <param name="phoneNumber">Số điện thoại người nhận.</param>
    /// <param name="message">Nội dung tin nhắn.</param>
    Task SendSmsAsync(string phoneNumber, string message);

    /// <summary>
    /// Gửi thông báo real-time qua SignalR.
    /// </summary>
    /// <param name="userId">ID người dùng nhận thông báo.</param>
    /// <param name="title">Tiêu đề thông báo.</param>
    /// <param name="message">Nội dung thông báo.</param>
    /// <param name="actionUrl">URL hành động liên kết (tùy chọn).</param>
    Task PushSignalRAsync(string userId, string title, string message, string? actionUrl = null);

    /// <summary>
    /// Lưu thông báo vào database.
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <param name="title">Tiêu đề thông báo.</param>
    /// <param name="message">Nội dung thông báo.</param>
    /// <param name="type">Loại thông báo.</param>
    /// <param name="actionUrl">URL hành động liên kết (tùy chọn).</param>
    Task LogNotificationAsync(string userId, string title, string message, NotificationType type, string? actionUrl = null);

    /// <summary>
    /// Lấy danh sách thông báo của người dùng.
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <param name="count">Số lượng thông báo cần lấy.</param>
    /// <returns>Danh sách thông báo.</returns>
    Task<IEnumerable<NotificationViewModel>> GetUserNotificationsAsync(string userId, int count = 20);

    /// <summary>
    /// Đánh dấu thông báo đã đọc.
    /// </summary>
    /// <param name="notificationId">ID thông báo.</param>
    Task MarkAsReadAsync(int notificationId);
}
