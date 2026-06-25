using MedicalBooking.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MedicalBooking.Web.Hubs;

/// <summary>
/// SignalR hub for real-time appointment updates, slot availability, and notifications.
/// </summary>
[Authorize]
public class AppointmentHub : Hub
{
    private readonly ILogger<AppointmentHub> _logger;

    public AppointmentHub(ILogger<AppointmentHub> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Patient joins a group to track their appointment status in real-time.
    /// </summary>
    public async Task JoinAppointmentGroup(int appointmentId)
    {
        var groupName = $"appointment-{appointmentId}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        _logger.LogInformation("User {UserId} joined appointment group {GroupName}",
            Context.UserIdentifier, groupName);
    }

    /// <summary>
    /// Leave an appointment tracking group.
    /// </summary>
    public async Task LeaveAppointmentGroup(int appointmentId)
    {
        var groupName = $"appointment-{appointmentId}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }

    /// <summary>
    /// Join the slot monitoring group for a specific doctor on a specific date.
    /// Used on the booking page to see real-time slot availability.
    /// </summary>
    public async Task JoinSlotGroup(int doctorProfileId, string date)
    {
        var groupName = $"slots-{doctorProfileId}-{date}";
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        _logger.LogInformation("User {UserId} joined slot group {GroupName}",
            Context.UserIdentifier, groupName);
    }

    /// <summary>
    /// Leave the slot monitoring group.
    /// </summary>
    public async Task LeaveSlotGroup(int doctorProfileId, string date)
    {
        var groupName = $"slots-{doctorProfileId}-{date}";
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }

    /// <summary>
    /// Join user-specific notification group for personal notifications.
    /// </summary>
    public async Task JoinUserGroup()
    {
        if (Context.UserIdentifier != null)
        {
            var groupName = $"user-{Context.UserIdentifier}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            _logger.LogInformation("User {UserId} joined notification group", Context.UserIdentifier);
        }
    }

    public override async Task OnConnectedAsync()
    {
        // Auto-join user notification group on connect
        if (Context.UserIdentifier != null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{Context.UserIdentifier}");
        }
        await base.OnConnectedAsync();
        _logger.LogInformation("Client connected: {ConnectionId}, User: {UserId}",
            Context.ConnectionId, Context.UserIdentifier);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Client disconnected: {ConnectionId}, User: {UserId}",
            Context.ConnectionId, Context.UserIdentifier);
        await base.OnDisconnectedAsync(exception);
    }
}

/// <summary>
/// Static helper class with extension methods for broadcasting SignalR messages
/// from services/controllers without directly depending on the Hub.
/// </summary>
public static class AppointmentHubExtensions
{
    /// <summary>
    /// Broadcast appointment status update to all clients tracking this appointment.
    /// </summary>
    public static async Task BroadcastAppointmentStatusUpdate(
        this IHubContext<AppointmentHub> hubContext,
        int appointmentId,
        AppointmentStatus status,
        string statusText)
    {
        await hubContext.Clients
            .Group($"appointment-{appointmentId}")
            .SendAsync("AppointmentStatusUpdated", new
            {
                AppointmentId = appointmentId,
                Status = status.ToString(),
                StatusText = statusText,
                UpdatedAt = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Broadcast slot availability update when someone books or cancels.
    /// </summary>
    public static async Task BroadcastSlotUpdate(
        this IHubContext<AppointmentHub> hubContext,
        int doctorProfileId,
        string date,
        int timeSlotId,
        int availableSlots,
        bool isFull)
    {
        await hubContext.Clients
            .Group($"slots-{doctorProfileId}-{date}")
            .SendAsync("SlotUpdated", new
            {
                TimeSlotId = timeSlotId,
                AvailableSlots = availableSlots,
                IsFull = isFull,
                UpdatedAt = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Send a personal notification to a specific user.
    /// </summary>
    public static async Task SendNotificationToUser(
        this IHubContext<AppointmentHub> hubContext,
        string userId,
        string title,
        string message,
        string? actionUrl = null)
    {
        await hubContext.Clients
            .Group($"user-{userId}")
            .SendAsync("ReceiveNotification", new
            {
                Title = title,
                Message = message,
                ActionUrl = actionUrl,
                CreatedAt = DateTime.UtcNow
            });
    }
}
