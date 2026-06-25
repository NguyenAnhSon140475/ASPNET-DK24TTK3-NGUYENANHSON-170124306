using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
namespace MedicalBooking.Common.Helpers;

public static class StringHelper
{
    public static string GenerateInvoiceNumber()
    {
        return $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
    }

    public static string FormatCurrency(decimal amount)
    {
        return string.Format(new CultureInfo("vi-VN"), "{0:C0}", amount);
    }

    public static string MaskPhoneNumber(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 4)
            return phone;

        return new string('*', phone.Length - 4) + phone.Substring(phone.Length - 4);
    }

    public static string GenerateSlug(string phrase)
    {
        if (string.IsNullOrEmpty(phrase)) return string.Empty;

        // Convert to lowercase
        var str = phrase.ToLowerInvariant();

        // Remove diacritics
        var normalizedString = str.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();
        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }
        str = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

        // Replace invalid characters with empty string
        str = Regex.Replace(str, @"[^a-z0-9\s-]", "");

        // Convert multiple spaces into one space
        str = Regex.Replace(str, @"\s+", " ").Trim();

        // Cut and trim
        str = str.Substring(0, str.Length <= 300 ? str.Length : 300).Trim();

        // Replace spaces with hyphens
        str = Regex.Replace(str, @"\s", "-");

        return str;
    }
}
