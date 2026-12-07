using Plugin.Maui.AiChat.Platform;
using Plugin.Maui.AiChat.Theming;

namespace Plugin.Maui.AiChat.Controls;

/// <summary>
/// A small button that copies text: an icon when it has one (<see cref="AiChatView.CopyIcon"/>), the text Copy
/// otherwise. After it copies it says "Copied", in the view's language, for a moment.
/// </summary>
internal sealed class CopyButton : Grid
{
    internal const double IconSize = 18;

    internal static readonly TimeSpan FeedbackDuration = TimeSpan.FromSeconds(2);

    internal static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(ImageSource), typeof(CopyButton), null,
        propertyChanged: static (bindable, _, _) => ((CopyButton)bindable).Refresh());

    private readonly Func<string?> _text;
    private readonly AiChatStrings _strings;
    private bool _copied;

    internal CopyButton(Func<string?> text, AiChatStrings strings, string description, string automationId)
    {
        _text = text;
        _strings = strings;

        IconView = new Image
        {
            WidthRequest = IconSize,
            HeightRequest = IconSize,
            Aspect = Aspect.AspectFit,
            InputTransparent = true,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
        };

        // The button stays on top of the icon, so taps and screen readers reach a button in both looks.
        Button = new Button
        {
            AutomationId = automationId,
            FontSize = 12,
            FontAttributes = FontAttributes.None,
            Padding = new Thickness(8, 0),
            MinimumHeightRequest = 32,
            MinimumWidthRequest = 32,
            BackgroundColor = Colors.Transparent,
        };
        ChatTheme.Apply(Button, Button.TextColorProperty, ChatTheme.Muted);
        SemanticProperties.SetDescription(Button, description);
        Button.Clicked += OnClicked;

        Add(IconView);
        Add(Button);
        Refresh();
    }

    /// <summary>The icon shown in place of the text Copy, bound to the view's; null shows the text.</summary>
    internal ImageSource? Icon => (ImageSource?)GetValue(IconProperty);

    internal Image IconView { get; }

    internal Button Button { get; }

    private void Refresh()
    {
        var showIcon = Icon is not null && !_copied;
        IconView.Source = Icon;
        IconView.IsVisible = showIcon;
        Button.Text = showIcon ? "" : _copied ? _strings.Copied : _strings.Copy;
    }

    private async void OnClicked(object? sender, EventArgs e)
    {
        if (_text() is not { } text)
        {
            return;
        }

        await PlatformActions.CopyText(text).ConfigureAwait(true);
        _copied = true;
        Refresh();
        Dispatcher.DispatchDelayed(FeedbackDuration, () =>
        {
            _copied = false;
            Refresh();
        });
    }
}
