using MedicalBooking.Common.Constants;

namespace MedicalBooking.Common.Helpers;

public static class DateTimeHelper
{
    public static DateTime ToVietnamTime(DateTime utcTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(utcTime, AppConstants.VietnamTimeZone);
    }

    public static DateTime ToUtcFromVietnam(DateTime vnTime)
    {
        return TimeZoneInfo.ConvertTimeToUtc(vnTime, AppConstants.VietnamTimeZone);
    }

    public static string GetTimeAgo(DateTime dateTime)
    {
        var timeSpan = DateTime.UtcNow - dateTime;

        if (timeSpan <= TimeSpan.FromSeconds(60))
            return "Vừa xong";
        if (timeSpan <= TimeSpan.FromMinutes(60))
            return $"{timeSpan.Minutes} phút trước";
        if (timeSpan <= TimeSpan.FromHours(24))
            return $"{timeSpan.Hours} giờ trước";
        if (timeSpan <= TimeSpan.FromDays(30))
            return $"{timeSpan.Days} ngày trước";
        if (timeSpan <= TimeSpan.FromDays(365))
            return $"{timeSpan.Days / 30} tháng trước";

        return $"{timeSpan.Days / 365} năm trước";
    }

    public static string FormatDate(DateTime date)
    {
        return ToVietnamTime(date).ToString(AppConstants.DateFormat);
    }

    public static string FormatDateTime(DateTime dateTime)
    {
        return ToVietnamTime(dateTime).ToString(AppConstants.DateTimeFormat);
    }
}
