using System.Globalization;

namespace Plugin.Maui.AiChat.Controls;

/// <summary>
/// Turns a row's state into the text its view shows, so the rows hold no texts and the view's
/// <see cref="AiChatStrings"/> decide the language.
/// </summary>
internal sealed class TextConverter<T>(Func<T, string> convert) : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is T state ? convert(state) : "";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
