using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý thông báo đa kênh.
/// </summary>
public class NotificationService : INotificationService
{
    public Task SendEmailAsync(string toEmail, string subject, string body)
    {
        // Mock gửi email
        Console.WriteLine($"Sending email to {toEmail}...");
        return Task.CompletedTask;
    }

    public Task SendSmsAsync(string phoneNumber, string message)
    {
        // Mock gửi sms
        Console.WriteLine($"Sending sms to {phoneNumber}...");
        return Task.CompletedTask;
    }

    public Task PushSignalRAsync(string userId, string title, string message, string? actionUrl = null)
    {
        // Mock push SignalR
        Console.WriteLine($"Pushing SignalR to {userId}...");
        return Task.CompletedTask;
    }

    public Task LogNotificationAsync(string userId, string title, string message, NotificationType type, string? actionUrl = null)
    {
        // Mock log vào db
        return Task.CompletedTask;
    }

    public Task<IEnumerable<NotificationViewModel>> GetUserNotificationsAsync(string userId, int count = 20)
    {
        throw new NotImplementedException();
    }

    public Task MarkAsReadAsync(int notificationId)
    {
        throw new NotImplementedException();
    }
}
