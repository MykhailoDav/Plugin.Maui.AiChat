namespace Plugin.Maui.AiChat.Tests.TestHelpers;

/// <summary>A clock stopped at one instant, in a time zone six hours behind UTC with no daylight saving time.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    internal static readonly TimeZoneInfo Zone = TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(-6), "Test", "Test");

    public DateTimeOffset Now { get; set; } = now;

    public override TimeZoneInfo LocalTimeZone => Zone;

    public override DateTimeOffset GetUtcNow() => Now.ToUniversalTime();

    /// <summary>A local time in <see cref="Zone"/>.</summary>
    internal static DateTimeOffset Local(int year, int month, int day, int hour, int minute)
        => new(year, month, day, hour, minute, 0, TimeSpan.FromHours(-6));
}
