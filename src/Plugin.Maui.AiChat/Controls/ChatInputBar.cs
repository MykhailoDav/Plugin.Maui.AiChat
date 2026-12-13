using Microsoft.Maui.Controls.Shapes;
using Plugin.Maui.AiChat.Theming;

namespace Plugin.Maui.AiChat.Controls;

/// <summary>The message field and one button: Send while idle, Stop while a response streams.</summary>
internal sealed partial class ChatInputBar : ContentView
{
    internal const string SendGlyph = "↑";
    internal const string StopGlyph = "■";

    // The distance from Send to the field's right and bottom edges in a field of one line.
    private const double ButtonGap = 4;

    private readonly AiChatView _owner;

    internal ChatInputBar(AiChatView owner)
    {
        _owner = owner;

        Editor = new Editor
        {
            AutomationId = "AiChatMessageField",
            AutoSize = EditorAutoSizeOption.TextChanges,
            MaximumHeightRequest = 140,
            FontSize = 16,
            BackgroundColor = Colors.Transparent,
            VerticalOptions = LayoutOptions.Center,
        };
        ChatTheme.Apply(Editor, Editor.TextColorProperty, ChatTheme.Text);
        ChatTheme.Apply(Editor, Editor.PlaceholderColorProperty, ChatTheme.Muted);
        Editor.TextChanged += (_, _) => Refresh();
        StylePlatformEditor();

        Button = new Button
        {
            AutomationId = "AiChatSendButton",
            WidthRequest = 36,
            MinimumWidthRequest = 36,
            MinimumHeightRequest = 36,
            HeightRequest = 36,
            CornerRadius = 18,
            Padding = 0,
            FontSize = 18,
            TextColor = ChatTheme.OnAccent,
            VerticalOptions = LayoutOptions.End,
        };
        Button.SetBinding(BackgroundColorProperty, static (AiChatView view) => view.AccentColor, source: owner);
        Button.Clicked += async (_, _) => await PressAsync().ConfigureAwait(true);

        var row = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, ColumnSpacing = 6 };
        row.Add(Editor);
        row.Add(Button, 1);

        Field = new Border
        {
            Padding = new Thickness(14, 2, 4, 2),
            Content = row,
        };
        ChatTheme.ApplyBrush(Field, Border.StrokeProperty, ChatTheme.Line);

        Padding = new Thickness(12, 6, 12, 10);
        Content = Field;
        RefreshFrame();
        RefreshColors();
        RefreshTexts();
        Refresh();
    }

    internal Editor Editor { get; }

    /// <summary>The rounded frame around the field and the button.</summary>
    internal Border Field { get; }

    /// <summary>Takes off what the platform draws around its text field, which the rounded field already frames.</summary>
    partial void StylePlatformEditor();

    internal Button Button { get; }

    internal void RefreshColors()
    {
        if (_owner.InputBackgroundColor is { } color)
        {
            Field.RemoveBinding(BackgroundColorProperty);
            Field.BackgroundColor = color;
        }
        else
        {
            ChatTheme.Apply(Field, BackgroundColorProperty, ChatTheme.Surface);
        }
    }

    internal void RefreshFrame()
    {
        Field.StrokeThickness = _owner.InputBorderWidth;
        Field.StrokeShape = new RoundRectangle { CornerRadius = _owner.InputCornerRadius };
        // MAUI types Shadow as not null, though null is its default, no shadow. A local null also keeps the app's
        // implicit Border style from giving the field one.
        Field.Shadow = _owner.InputShadow!;
        Field.MinimumHeightRequest = _owner.InputMinimumHeight;

        // Send keeps one distance to the field's right and bottom edges, centered on the least height when the field
        // has one, and stays at the bottom when the text grows.
        var gap = Math.Max(ButtonGap, (_owner.InputMinimumHeight - Button.HeightRequest) / 2);
        Button.Margin = new Thickness(0, 0, gap - Field.Padding.Right, gap - Field.Padding.Bottom);
    }

    internal void RefreshTexts() => Editor.Placeholder = _owner.Placeholder ?? _owner.Strings.Placeholder;

    internal void Refresh()
    {
        var session = _owner.Session;
        var busy = session?.IsBusy == true;
        Button.Text = busy ? StopGlyph : SendGlyph;
        SemanticProperties.SetDescription(Button, busy ? _owner.Strings.Stop : _owner.Strings.Send);
        Button.IsEnabled = session is not null && (busy || !string.IsNullOrWhiteSpace(Editor.Text));
        Button.Opacity = Button.IsEnabled ? 1 : 0.4;
    }

    // The button is disabled when there is nothing to do, but a click can still be on its way when that changes.
    internal Task PressAsync()
    {
        if (_owner.Session is not { } session)
        {
            return Task.CompletedTask;
        }

        if (session.IsBusy)
        {
            session.Stop();
            return Task.CompletedTask;
        }

        var text = Editor.Text?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return Task.CompletedTask;
        }

        Editor.Text = "";
        return _owner.SendAsync(text);
    }
}
