using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Plugin.Maui.AiChat.Controls;
using Plugin.Maui.AiChat.Theming;

namespace Plugin.Maui.AiChat;

/// <summary>
/// A chat with an AI model: the conversation of an <see cref="AiChatSession"/>, streamed as Markdown, with tool
/// calls, approvals and reasoning, and a message field with Send and Stop. Light and dark themes are built in, and
/// the texts follow the language of the device (<see cref="Strings"/>).
/// </summary>
/// <example>
/// <code language="xaml"><![CDATA[
/// <chat:AiChatView Session="{Binding Chat}" />
/// ]]></code>
/// </example>
public partial class AiChatView : ContentView
{
    /// <summary>Identifies the <see cref="Session"/> bindable property.</summary>
    public static readonly BindableProperty SessionProperty = BindableProperty.Create(
        nameof(Session), typeof(AiChatSession), typeof(AiChatView), null, propertyChanged: OnSessionChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(AiChatView), null,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshTexts());

    /// <summary>Identifies the <see cref="Strings"/> bindable property.</summary>
    public static readonly BindableProperty StringsProperty = BindableProperty.Create(
        nameof(Strings), typeof(AiChatStrings), typeof(AiChatView), null,
        validateValue: static (_, value) => value is not null,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).OnStringsChanged(),
        defaultValueCreator: static _ => AiChatStrings.ForCulture(CultureInfo.CurrentUICulture));

    /// <summary>Identifies the <see cref="ShowTimestamps"/> bindable property.</summary>
    public static readonly BindableProperty ShowTimestampsProperty = BindableProperty.Create(
        nameof(ShowTimestamps), typeof(bool), typeof(AiChatView), false);

    /// <summary>Identifies the <see cref="AccentColor"/> bindable property.</summary>
    public static readonly BindableProperty AccentColorProperty = BindableProperty.Create(
        nameof(AccentColor), typeof(Color), typeof(AiChatView), ChatTheme.DefaultAccent);

    /// <summary>Identifies the <see cref="InputBackgroundColor"/> bindable property.</summary>
    public static readonly BindableProperty InputBackgroundColorProperty = BindableProperty.Create(
        nameof(InputBackgroundColor), typeof(Color), typeof(AiChatView), null,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshColors());

    /// <summary>Identifies the <see cref="InputBorderWidth"/> bindable property.</summary>
    public static readonly BindableProperty InputBorderWidthProperty = BindableProperty.Create(
        nameof(InputBorderWidth), typeof(double), typeof(AiChatView), 1.0,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshFrame());

    /// <summary>Identifies the <see cref="InputShadow"/> bindable property.</summary>
    public static readonly BindableProperty InputShadowProperty = BindableProperty.Create(
        nameof(InputShadow), typeof(Shadow), typeof(AiChatView), null,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshFrame());

    /// <summary>Identifies the <see cref="InputMinimumHeight"/> bindable property.</summary>
    public static readonly BindableProperty InputMinimumHeightProperty = BindableProperty.Create(
        nameof(InputMinimumHeight), typeof(double), typeof(AiChatView), -1.0,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshFrame());

    /// <summary>Identifies the <see cref="InputCornerRadius"/> bindable property.</summary>
    public static readonly BindableProperty InputCornerRadiusProperty = BindableProperty.Create(
        nameof(InputCornerRadius), typeof(double), typeof(AiChatView), 22.0,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.RefreshFrame());

    /// <summary>Identifies the <see cref="CopyIcon"/> bindable property.</summary>
    public static readonly BindableProperty CopyIconProperty = BindableProperty.Create(
        nameof(CopyIcon), typeof(ImageSource), typeof(AiChatView), null);

    /// <summary>Identifies the <see cref="EmptyView"/> bindable property.</summary>
    public static readonly BindableProperty EmptyViewProperty = BindableProperty.Create(
        nameof(EmptyView), typeof(View), typeof(AiChatView), null,
        propertyChanged: static (bindable, _, value) => ((AiChatView)bindable).List.EmptyView = value);

    // Follows the session's IsBusy through a binding, which MAUI holds weakly, so the session does not keep the view alive.
    private static readonly BindableProperty IsSessionBusyProperty = BindableProperty.Create(
        "IsSessionBusy", typeof(bool?), typeof(AiChatView), null,
        propertyChanged: static (bindable, _, _) => ((AiChatView)bindable).Input.Refresh());

    private readonly FollowEnd _follow = new();
    private bool _scrollScheduled;

    /// <summary>Creates a view with no session; set <see cref="Session"/> to show one.</summary>
    public AiChatView()
    {
        List = new CollectionView
        {
            AutomationId = "AiChatList",
            SelectionMode = SelectionMode.None,
            ItemTemplate = new ChatItemTemplateSelector(this),
            // BackgroundColor too: the MAUI template's implicit BoxView style paints it dark.
            Footer = new BoxView { HeightRequest = 8, Color = Colors.Transparent, BackgroundColor = Colors.Transparent },
        };
        List.Scrolled += (_, e) => _follow.OnScrolled(e.VerticalDelta, e.VerticalOffset, e.LastVisibleItemIndex, Session?.Items.Count ?? 0, List.Height);
        Input = new ChatInputBar(this);

        var layout = new Grid { RowDefinitions = { new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto) } };
        layout.Add(List);
        layout.Add(Input, 0, 1);
        Content = layout;

        // Clear of the status bar, notch and home indicator on an edge-to-edge page.
        SafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.Container);
        Loaded += OnLoaded;

        SetBinding(IsSessionBusyProperty, Binding.Create(static (AiChatView view) => view.Session?.IsBusy, source: this));
        ScrollToItem = index =>
        {
            List.ScrollTo(index, position: ScrollToPosition.End, animate: false);
            ScrollPastEnd();
        };
    }

    /// <summary>
    /// Gets or sets the conversation to show. Keep the session in a view model so it outlives the page. The default is
    /// <see langword="null"/>, which shows an empty chat with the message field disabled.
    /// </summary>
    public AiChatSession? Session
    {
        get => (AiChatSession?)GetValue(SessionProperty);
        set => SetValue(SessionProperty, value);
    }

    /// <summary>
    /// Gets or sets the hint in the empty message field. The default is <see langword="null"/>: the
    /// <see cref="AiChatStrings.Placeholder"/> of <see cref="Strings"/>, such as "Message".
    /// </summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>
    /// Gets or sets the texts of the view, such as <see cref="AiChatStrings.Spanish"/>. The default is
    /// <see cref="AiChatStrings.ForCulture"/> of <see cref="CultureInfo.CurrentUICulture"/> when the view is created.
    /// Null is ignored.
    /// </summary>
    public AiChatStrings Strings
    {
        get => (AiChatStrings)GetValue(StringsProperty);
        set => SetValue(StringsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether messages show when they were sent, next to their copy button: the time today, then
    /// "Yesterday", the weekday and the date (<see cref="AiChatStrings.Culture"/>). Messages without
    /// <see cref="Microsoft.Extensions.AI.ChatMessage.CreatedAt"/> show none. The default is <see langword="false"/>.
    /// </summary>
    public bool ShowTimestamps
    {
        get => (bool)GetValue(ShowTimestampsProperty);
        set => SetValue(ShowTimestampsProperty, value);
    }

    /// <summary>
    /// Gets or sets the color of the user's messages, the Send button and Approve. White text goes on it, so pick a
    /// color dark enough for that. The default is #512BD4, the purple of the .NET MAUI app template.
    /// </summary>
    public Color AccentColor
    {
        get => (Color)GetValue(AccentColorProperty);
        set => SetValue(AccentColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the background of the message field, such as white on a tinted page. The default is
    /// <see langword="null"/>: a light gray, or a dark gray in the dark theme.
    /// </summary>
    public Color? InputBackgroundColor
    {
        get => (Color?)GetValue(InputBackgroundColorProperty);
        set => SetValue(InputBackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the line around the message field; 0 takes it off, such as for a field with
    /// <see cref="InputShadow"/>. The default is 1.
    /// </summary>
    public double InputBorderWidth
    {
        get => (double)GetValue(InputBorderWidthProperty);
        set => SetValue(InputBorderWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the radius of the message field's corners, such as 16 to match the app's other fields. The default
    /// is 22, round ends on a field of one line.
    /// </summary>
    public double InputCornerRadius
    {
        get => (double)GetValue(InputCornerRadiusProperty);
        set => SetValue(InputCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow of the message field, such as a soft one with <see cref="InputBorderWidth"/> 0. The
    /// default is <see langword="null"/>, no shadow.
    /// </summary>
    public Shadow? InputShadow
    {
        get => (Shadow?)GetValue(InputShadowProperty);
        set => SetValue(InputShadowProperty, value);
    }

    /// <summary>
    /// Gets or sets the least height of the message field, such as 56 to match the app's other fields; it still grows
    /// with the text, and Send stays centered on that height. The default is -1: the height of one line of text.
    /// </summary>
    public double InputMinimumHeight
    {
        get => (double)GetValue(InputMinimumHeightProperty);
        set => SetValue(InputMinimumHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon of the copy buttons under messages, shown at 18 by 18 in place of the text Copy; they say
    /// "Copied" for a moment after copying either way. Use an <see cref="AppThemeBinding"/> for an icon per theme. The
    /// default is <see langword="null"/>, which shows the text (<see cref="AiChatStrings.Copy"/>).
    /// </summary>
    public ImageSource? CopyIcon
    {
        get => (ImageSource?)GetValue(CopyIconProperty);
        set => SetValue(CopyIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the view shown while the conversation is empty, such as a greeting or suggested questions. The
    /// default is <see langword="null"/>.
    /// </summary>
    public View? EmptyView
    {
        get => (View?)GetValue(EmptyViewProperty);
        set => SetValue(EmptyViewProperty, value);
    }

    internal CollectionView List { get; }

    internal ChatInputBar Input { get; }

    internal FollowEnd Follow => _follow;

    /// <summary>The clock the timestamps are written against; replaceable for the tests.</summary>
    internal TimeProvider Time { get; set; } = TimeProvider.System;

    /// <summary>Scrolls the list to the end of an item; replaceable because a list without a handler does not scroll.</summary>
    internal Action<int> ScrollToItem { get; set; }

    /// <summary>
    /// Follows the end when a row changes size: the platform measures a row after its content changes, so a scroll
    /// made at the change itself stops short of the new end.
    /// </summary>
    internal View Track(View row)
    {
        var height = row.Height;
        row.SizeChanged += (_, _) =>
        {
            if (row.Height < height)
            {
                _follow.OnRowShrank(height - row.Height);
            }

            height = row.Height;
            if (_follow.IsFollowing)
            {
                ScheduleScrollToEnd();
            }
        };
        return row;
    }

    /// <summary>Finishes a scroll to the end where the platform stops short of it.</summary>
    partial void ScrollPastEnd();

    internal Task SendAsync(string text)
    {
        _follow.Follow();
        return Session!.SendAsync(text);
    }

    // The rows take their texts when they are created, so new templates rebuild them in the new language.
    private void OnStringsChanged()
    {
        List.ItemTemplate = new ChatItemTemplateSelector(this);
        Input.RefreshTexts();
        Input.Refresh();
    }

    [ExcludeFromCodeCoverage(Justification = "Loaded needs a window; the UI tests cover it.")]
    private void OnLoaded(object? sender, EventArgs e) => KeyboardSafeArea.Apply(this);

    private static void OnSessionChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var view = (AiChatView)bindable;
        if (oldValue is AiChatSession old)
        {
            old.ItemsChanged -= view.OnItemsChanged;
        }

        var session = (AiChatSession?)newValue;
        view.List.ItemsSource = session?.Items;
        if (session is not null)
        {
            session.ItemsChanged += view.OnItemsChanged;
        }

        view.Input.Refresh();
        view._follow.Follow();
        view.ScheduleScrollToEnd();
    }

    private void OnItemsChanged(object? sender, EventArgs e)
    {
        if (_follow.IsFollowing)
        {
            ScheduleScrollToEnd();
        }
    }

    // Many tokens arrive between frames; one pending scroll covers them all, and at most every render of the answer.
    private void ScheduleScrollToEnd()
    {
        if (_scrollScheduled)
        {
            return;
        }

        _scrollScheduled = true;
        Dispatcher.DispatchDelayed(MarkdownView.StreamingRenderInterval, ScrollToEnd);
    }

    private void ScrollToEnd()
    {
        _scrollScheduled = false;
        if (Session is { Items.Count: > 0 } session)
        {
            ScrollToItem(session.Items.Count - 1);
        }
    }
}
