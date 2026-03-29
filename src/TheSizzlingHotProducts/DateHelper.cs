using System.Globalization;

namespace TheSizzlingHotProducts;

public static class DateHelper
{
    private const string RangeValidationMessage = "Start date must be on or before end date.";
    public static bool TryValidateDate(string date, out string validationError)
    {
        if (!IsValidDate(date))
        {
            validationError = GetInvalidDateFormatMessage();
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public static bool TryValidateDateRange(string startDate, string endDate, out string validationError)
    {
        if (!TryValidateDate(startDate, out validationError) || !TryValidateDate(endDate, out validationError))
        {
            return false;
        }

        if (!IsStartDateBeforeOrEqual(startDate, endDate))
        {
            validationError = RangeValidationMessage;
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public static bool IsValidDate(string date)
    {
        return TryParseDate(date, out _);
    }

    public static bool IsStartDateBeforeOrEqual(string startDate, string endDate)
    {
        var isStartParsed = TryParseDate(startDate, out var start);
        var isEndParsed = TryParseDate(endDate, out var end);

        return isStartParsed && isEndParsed && start <= end;
    }

    public static bool IsSameDate(string leftDate, string rightDate)
    {
        if (!IsValidDate(leftDate) || !IsValidDate(rightDate))
        {
            return false;
        }

        return IsStartDateBeforeOrEqual(leftDate, rightDate)
            && IsStartDateBeforeOrEqual(rightDate, leftDate);
    }

    public static bool IsDateInRange(string date, string startDate, string endDate)
    {
        if (!IsValidDate(date))
        {
            return false;
        }

        return IsStartDateBeforeOrEqual(startDate, date)
            && IsStartDateBeforeOrEqual(date, endDate);
    }

    private static bool TryParseDate(string date, out DateOnly parsedDate)
    {
        return DateOnly.TryParseExact(
            date,
            Constants.DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out parsedDate);
    }

    private static string GetInvalidDateFormatMessage()
    {
        return $"Please provide valid date(s) in {Constants.DateFormat} format.";
    }
}
