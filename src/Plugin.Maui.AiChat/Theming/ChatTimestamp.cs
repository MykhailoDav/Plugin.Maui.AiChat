namespace Plugin.Maui.AiChat.Theming;

/// <summary>
/// Writes when a message was sent, as short as it can be read: the time today, "Yesterday" and the time, the weekday
/// and the time within the week, the date this year, and the date with the year before that.
/// </summary>
internal static class ChatTimestamp
{
    internal static string Format(DateTimeOffset sent, TimeProvider time, AiChatStrings strings)
    {
        var now = time.GetLocalNow();
        var local = TimeZoneInfo.ConvertTime(sent, time.LocalTimeZone);
        var days = (now.Date - local.Date).Days;
        var culture = strings.Culture;
        var clock = local.ToString("t", culture);

        if (days <= 0)
        {
            return clock;
        }

        if (days == 1)
        {
            return $"{strings.Yesterday} {clock}";
        }

        if (days < 7)
        {
            return $"{local.ToString("ddd", culture)} {clock}";
        }

        return local.ToString(local.Year == now.Year ? strings.DateFormat : strings.DateWithYearFormat, culture);
    }
}
