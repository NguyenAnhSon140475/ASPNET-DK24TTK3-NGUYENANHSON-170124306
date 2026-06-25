namespace MedicalBooking.Common.Constants;

public static class AppConstants
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    public const int DefaultSlotDurationMinutes = 30;
    public const int MaxPatientsPerSlot = 1;
    public const int ReminderHoursBeforeAppointment = 24;
    public const int NoShowTimeoutMinutes = 15;
    public const int SlotCleanupMonths = 3;
    
    public const string DateFormat = "dd/MM/yyyy";
    public const string TimeFormat = "HH:mm";
    public const string DateTimeFormat = "dd/MM/yyyy HH:mm";
    
    public static readonly TimeZoneInfo VietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
}
