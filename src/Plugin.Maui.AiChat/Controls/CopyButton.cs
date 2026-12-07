using Plugin.Maui.AiChat.Platform;
using Plugin.Maui.AiChat.Theming;

namespace Plugin.Maui.AiChat.Controls;

/// <summary>A small text button that copies text and says "Copied", in the view's language, for a moment.</summary>
internal sealed class CopyButton : Button
{
    internal static readonly TimeSpan FeedbackDuration = TimeSpan.FromSeconds(2);

    private readonly Func<string?> _text;
    private readonly AiChatStrings _strings;

    internal CopyButton(Func<string?> text, AiChatStrings strings, string description)
    {
        _text = text;
        _strings = strings;
        Text = strings.Copy;
        FontSize = 12;
        FontAttributes = FontAttributes.None;
        Padding = new Thickness(8, 0);
        MinimumHeightRequest = 32;
        BackgroundColor = Colors.Transparent;
        ChatTheme.Apply(this, TextColorProperty, ChatTheme.Muted);
        SemanticProperties.SetDescription(this, description);
        Clicked += OnClicked;
    }

    private async void OnClicked(object? sender, EventArgs e)
    {
        if (_text() is not { } text)
        {
            return;
        }

        await PlatformActions.CopyText(text).ConfigureAwait(true);
        Text = _strings.Copied;
        Dispatcher.DispatchDelayed(FeedbackDuration, () => Text = _strings.Copy);
    }
}
