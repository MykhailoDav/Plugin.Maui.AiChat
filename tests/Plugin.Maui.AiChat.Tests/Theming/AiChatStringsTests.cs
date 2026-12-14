using System.Globalization;
using Plugin.Maui.AiChat.Tests.TestHelpers;
using Plugin.Maui.AiChat.Theming;

namespace Plugin.Maui.AiChat.Tests.Theming;

public class AiChatStringsTests
{
    public static TheoryData<string, string> Cultures => new()
    {
        { "en-US", "Message" },
        { "es-MX", "Mensaje" },
        { "es", "Mensaje" },
        { "pt-BR", "Mensagem" },
        { "fr-CA", "Message" },
        { "de-DE", "Nachricht" },
        { "ja-JP", "Message" },
        { "", "Message" },
    };

    [Theory]
    [MemberData(nameof(Cultures))]
    public void Picks_the_language_of_a_culture(string culture, string placeholder)
        => Assert.Equal(placeholder, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo(culture)).Placeholder);

    [Fact]
    public void Picks_each_built_in_language()
    {
        Assert.Same(AiChatStrings.English, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo("en")));
        Assert.Same(AiChatStrings.Spanish, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo("es-ES")));
        Assert.Same(AiChatStrings.Portuguese, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo("pt-PT")));
        Assert.Same(AiChatStrings.French, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo("fr-FR")));
        Assert.Same(AiChatStrings.German, AiChatStrings.ForCulture(CultureInfo.GetCultureInfo("de-AT")));
        Assert.Throws<ArgumentNullException>(() => AiChatStrings.ForCulture(null!));
    }

    [Fact]
    public void Every_language_has_every_text()
    {
        AiChatStrings[] languages = [AiChatStrings.English, AiChatStrings.Spanish, AiChatStrings.Portuguese, AiChatStrings.French, AiChatStrings.German];
        var texts = typeof(AiChatStrings).GetProperties().Where(p => p.PropertyType == typeof(string)).ToList();

        Assert.Equal(23, texts.Count);
        foreach (var language in languages)
        {
            Assert.All(texts, text => Assert.False(string.IsNullOrWhiteSpace((string?)text.GetValue(language)), text.Name));
            Assert.Equal(language.Culture.TwoLetterISOLanguageName, AiChatStrings.ForCulture(language.Culture).Culture.TwoLetterISOLanguageName);
        }

        // The other languages translate what English says, apart from words that are the same.
        Assert.All(languages.Skip(1), language => Assert.NotEqual(AiChatStrings.English.CopyAnswer, language.CopyAnswer));
    }

    [Fact]
    public void Changes_a_text_with_a_with_expression()
    {
        var strings = AiChatStrings.Spanish with { Placeholder = "Pregúntame algo" };

        Assert.Equal("Pregúntame algo", strings.Placeholder);
        Assert.Equal("Enviar", strings.Send);
        Assert.NotEqual(AiChatStrings.Spanish, strings);
        Assert.Equal(AiChatStrings.Spanish, AiChatStrings.Spanish with { });
    }
}

public class ChatTimestampTests
{
    private static readonly FixedTimeProvider Clock = new(FixedTimeProvider.Local(2026, 12, 7, 10, 15));

    public static TheoryData<DateTimeOffset, string> English => new()
    {
        { FixedTimeProvider.Local(2026, 12, 7, 9, 5), "9:05 AM" },
        // A time ahead of the clock, such as a server's, is still today.
        { FixedTimeProvider.Local(2026, 12, 7, 23, 59), "11:59 PM" },
        { FixedTimeProvider.Local(2026, 12, 6, 18, 40), "Yesterday 6:40 PM" },
        { FixedTimeProvider.Local(2026, 12, 2, 18, 40), "Wed 6:40 PM" },
        { FixedTimeProvider.Local(2026, 11, 30, 8, 0), "Nov 30" },
        { FixedTimeProvider.Local(2025, 11, 24, 8, 0), "Nov 24, 2025" },
        // 01:30 UTC on December 7 is still December 6 in the clock's zone.
        { new DateTimeOffset(2026, 12, 7, 1, 30, 0, TimeSpan.Zero), "Yesterday 7:30 PM" },
    };

    [Theory]
    [MemberData(nameof(English))]
    public void Writes_a_time_as_short_as_it_can_be_read(DateTimeOffset sent, string expected)
        => Assert.Equal(expected, Normalize(ChatTimestamp.Format(sent, Clock, AiChatStrings.English)));

    [Fact]
    public void Writes_in_the_language_of_the_strings()
    {
        var spanish = CultureInfo.GetCultureInfo("es");

        Assert.Equal("Ayer " + FixedTimeProvider.Local(2026, 12, 6, 18, 40).ToString("t", spanish),
            ChatTimestamp.Format(FixedTimeProvider.Local(2026, 12, 6, 18, 40), Clock, AiChatStrings.Spanish));
        Assert.Equal(FixedTimeProvider.Local(2026, 11, 24, 8, 0).ToString("d MMM", spanish),
            ChatTimestamp.Format(FixedTimeProvider.Local(2026, 11, 24, 8, 0), Clock, AiChatStrings.Spanish));
        Assert.StartsWith("24", ChatTimestamp.Format(FixedTimeProvider.Local(2025, 11, 24, 8, 0), Clock, AiChatStrings.Spanish), StringComparison.Ordinal);
        Assert.EndsWith("2025", ChatTimestamp.Format(FixedTimeProvider.Local(2025, 11, 24, 8, 0), Clock, AiChatStrings.Spanish), StringComparison.Ordinal);
    }

    // ICU writes a narrow no-break space before AM and PM.
    private static string Normalize(string text) => text.Replace(' ', ' ');
}
