using Microsoft.Extensions.AI;
using Microsoft.Maui.Controls.Shapes;
using Plugin.Maui.AiChat.Controls;
using Plugin.Maui.AiChat.Tests.TestHelpers;

namespace Plugin.Maui.AiChat.Tests.Controls;

public class AiChatViewTests
{
    private static void Click(Button button) => ((IButtonController)button).SendClicked();

    [Fact]
    public void Starts_without_a_session_and_with_its_defaults()
    {
        var view = new AiChatView();

        Assert.Null(view.Session);
        Assert.Null(view.Placeholder);
        Assert.Same(AiChatStrings.English, view.Strings);
        Assert.False(view.ShowTimestamps);
        Assert.Equal(Color.FromArgb("#512BD4"), view.AccentColor);
        Assert.Null(view.EmptyView);
        Assert.Null(view.InputBackgroundColor);
        Assert.Null(view.CopyIcon);
        Assert.Equal(Color.FromArgb("#F4F4F5"), view.Input.Field.BackgroundColor);
        Assert.Equal("Message", view.Input.Editor.Placeholder);
        Assert.False(view.Input.Button.IsEnabled);
        Assert.Equal(0.4, view.Input.Button.Opacity);
        Assert.Equal(ChatInputBar.SendGlyph, view.Input.Button.Text);
    }

    [Fact]
    public void Keeps_the_space_after_the_last_row_clear_of_the_apps_BoxView_style()
    {
        // The MAUI template's implicit BoxView style sets a dark BackgroundColor; a local value wins over it.
        var footer = Assert.IsType<BoxView>(new AiChatView().List.Footer);

        Assert.Equal(Colors.Transparent, footer.BackgroundColor);
        Assert.Equal(Colors.Transparent, footer.Color);
    }

    [Fact]
    public void Passes_its_properties_to_the_parts()
    {
        var empty = new Label { Text = "Ask me anything" };
        var view = new AiChatView { Placeholder = "Ask", AccentColor = Colors.Teal, EmptyView = empty };

        Assert.Equal("Ask", view.Input.Editor.Placeholder);
        Assert.Equal(Colors.Teal, view.Input.Button.BackgroundColor);
        Assert.Same(empty, view.List.EmptyView);
    }

    [Fact]
    public void Paints_the_message_field_with_its_input_background_until_it_is_cleared()
    {
        var view = new AiChatView { InputBackgroundColor = Colors.White };
        Assert.Equal(Colors.White, view.Input.Field.BackgroundColor);

        view.InputBackgroundColor = Colors.Ivory;
        Assert.Equal(Colors.Ivory, view.Input.Field.BackgroundColor);

        view.InputBackgroundColor = null;
        Assert.Equal(Color.FromArgb("#F4F4F5"), view.Input.Field.BackgroundColor);
    }

    [Fact]
    public void Frames_the_message_field_with_a_thin_line_and_no_shadow_by_default()
    {
        var view = new AiChatView();

        Assert.Null(view.InputShadow);
        Assert.Equal(1, view.InputBorderWidth);
        Assert.Equal(-1, view.InputMinimumHeight);
        Assert.Equal(22, view.InputCornerRadius);
        Assert.Equal(new CornerRadius(22), Assert.IsType<RoundRectangle>(view.Input.Field.StrokeShape).CornerRadius);
        Assert.Null(view.Input.Field.Shadow);
        Assert.Equal(1, view.Input.Field.StrokeThickness);
        Assert.Equal(-1, view.Input.Field.MinimumHeightRequest);
        Assert.Equal(new Thickness(0, 0, 0, 2), view.Input.Button.Margin);
    }

    [Fact]
    public void Gives_the_message_field_its_shadow_and_border_width()
    {
        var shadow = new Shadow { Radius = 8, Opacity = 0.08f };
        var view = new AiChatView { InputShadow = shadow, InputBorderWidth = 0 };

        Assert.Same(shadow, view.Input.Field.Shadow);
        Assert.Equal(0, view.Input.Field.StrokeThickness);

        view.InputShadow = null;
        view.InputBorderWidth = 2;
        Assert.Null(view.Input.Field.Shadow);
        Assert.Equal(2, view.Input.Field.StrokeThickness);
    }

    [Fact]
    public void Rounds_the_message_field_with_its_corner_radius()
    {
        var view = new AiChatView { InputCornerRadius = 16 };
        Assert.Equal(new CornerRadius(16), Assert.IsType<RoundRectangle>(view.Input.Field.StrokeShape).CornerRadius);

        view.InputCornerRadius = 0;
        Assert.Equal(new CornerRadius(0), Assert.IsType<RoundRectangle>(view.Input.Field.StrokeShape).CornerRadius);
    }

    [Fact]
    public void Centers_Send_in_a_taller_message_field_as_far_from_the_right_as_from_the_bottom()
    {
        var view = new AiChatView { InputMinimumHeight = 56 };

        // A 36 button in a 56 field: 10 to the field's edges, of which its padding gives 4 on the right and 2 below.
        Assert.Equal(56, view.Input.Field.MinimumHeightRequest);
        Assert.Equal(new Thickness(0, 0, 6, 8), view.Input.Button.Margin);

        view.InputMinimumHeight = 30;
        Assert.Equal(30, view.Input.Field.MinimumHeightRequest);
        Assert.Equal(new Thickness(0, 0, 0, 2), view.Input.Button.Margin);
    }

    [Fact]
    public void Shows_the_items_of_its_session()
    {
        var session = new AiChatSession(new ScriptedChatClient());
        var view = new AiChatView { Session = session };

        Assert.Same(session.Items, view.List.ItemsSource);

        view.Session = null;
        Assert.Null(view.List.ItemsSource);
    }

    [Fact]
    public void Enables_Send_for_text_and_shows_Stop_while_busy()
    {
        var gate = new TaskCompletionSource();
        var session = new AiChatSession(new ScriptedChatClient().Respond(token => ScriptedChatClient.StreamThenWait(
            [new ChatResponseUpdate(ChatRole.Assistant, "…")], gate.Task, [], honorCancellation: true, token)));
        var view = new AiChatView { Session = session };
        var button = view.Input.Button;

        Assert.False(button.IsEnabled);
        view.Input.Editor.Text = "  ";
        Assert.False(button.IsEnabled);
        view.Input.Editor.Text = " Hi ";
        Assert.True(button.IsEnabled);
        Assert.Equal(1, button.Opacity);

        Click(button);

        Assert.Equal("", view.Input.Editor.Text);
        Assert.Equal("Hi", session.Messages[0].Text);
        Assert.Equal(ChatInputBar.StopGlyph, button.Text);
        Assert.True(button.IsEnabled);
        Assert.Equal("Stop", SemanticProperties.GetDescription(button));

        Click(button);

        Assert.False(session.IsBusy);
        Assert.Equal(ChatInputBar.SendGlyph, button.Text);
        Assert.Equal("Send", SemanticProperties.GetDescription(button));
    }

    [Fact]
    public async Task The_button_does_nothing_without_a_session_or_text()
    {
        var client = new ScriptedChatClient();
        var view = new AiChatView();

        await view.Input.PressAsync();

        view.Session = new AiChatSession(client);
        view.Input.Editor.Text = null;
        await view.Input.PressAsync();
        view.Input.Editor.Text = "   ";
        await view.Input.PressAsync();

        Assert.Empty(client.Requests);
    }

    [Fact]
    public async Task Follows_the_end_of_the_conversation_until_the_user_scrolls_up()
    {
        var client = new ScriptedChatClient().RespondText("One").RespondText("Two").RespondText("Three");
        var session = new AiChatSession(client);
        var view = new AiChatView();
        var scrolls = new List<int>();
        view.ScrollToItem = scrolls.Add;

        view.Session = session;
        Assert.Empty(scrolls);

        await session.SendAsync("First");
        Assert.Equal(1, scrolls[^1]);

        view.Follow.OnScrolled(delta: -40, offset: 0, lastVisibleIndex: 0, count: 2, viewport: 100);
        scrolls.Clear();
        await session.SendAsync("Second");
        Assert.Empty(scrolls);

        view.Input.Editor.Text = "Third";
        Click(view.Input.Button);
        await Task.Yield();
        Assert.NotEmpty(scrolls);
    }

    [Fact]
    public void Scrolls_once_for_all_the_changes_before_the_dispatcher_runs()
    {
        using var dispatcher = QueuedDispatcher.Use();
        var session = new AiChatSession(new ScriptedChatClient(), dispatcher: null);
        var view = new AiChatView();
        var scrolls = 0;
        view.ScrollToItem = _ => scrolls++;
        view.Session = session;

        session.Load([new ChatMessage(ChatRole.User, "a"), new ChatMessage(ChatRole.Assistant, "b")]);
        dispatcher.RunAll();

        Assert.Equal(1, scrolls);
    }

    [Fact]
    public void Stops_listening_to_a_session_it_no_longer_shows()
    {
        var old = new AiChatSession(new ScriptedChatClient());
        var view = new AiChatView { Session = old };
        view.Session = new AiChatSession(new ScriptedChatClient());
        var scrolls = 0;
        view.ScrollToItem = _ => scrolls++;

        old.Load([new ChatMessage(ChatRole.User, "a")]);

        Assert.Equal(0, scrolls);
    }

    [Fact]
    public void Follows_the_end_when_a_row_grows()
    {
        var session = new AiChatSession(new ScriptedChatClient());
        session.Load([new ChatMessage(ChatRole.User, "a"), new ChatMessage(ChatRole.Assistant, "b")]);
        var view = new AiChatView { Session = session };
        var scrolls = new List<int>();
        view.ScrollToItem = scrolls.Add;
        var selector = (DataTemplateSelector)view.List.ItemTemplate;
        var row = (View)selector.SelectTemplate(session.Items[1], view.List).CreateContent();

        ((IView)row).Arrange(new Rect(0, 0, 300, 100));
        Assert.Equal([1], scrolls);

        view.Follow.OnScrolled(-40, 0, 0, 2, 100);
        ((IView)row).Arrange(new Rect(0, 0, 300, 200));
        Assert.Equal([1], scrolls);
    }

    [Fact]
    public void Learns_from_the_users_scrolling()
    {
        var view = new AiChatView();
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = 400, VerticalOffset = 400, LastVisibleItemIndex = -1 });
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = -10, VerticalOffset = 390, LastVisibleItemIndex = -1 });
        Assert.False(view.Follow.IsFollowing);

        view.Session = new AiChatSession(new ScriptedChatClient());
        view.Session.Load([new ChatMessage(ChatRole.User, "a"), new ChatMessage(ChatRole.Assistant, "b")]);
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = 400, VerticalOffset = 400, LastVisibleItemIndex = 1 });
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = -300, VerticalOffset = 100, LastVisibleItemIndex = 0 });
        Assert.False(view.Follow.IsFollowing);
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = 290, VerticalOffset = 390, LastVisibleItemIndex = 1 });
        Assert.True(view.Follow.IsFollowing);
    }

    [Fact]
    public void A_shrinking_row_does_not_stop_following()
    {
        var session = new AiChatSession(new ScriptedChatClient());
        session.Load([new ChatMessage(ChatRole.User, "a"), new ChatMessage(ChatRole.Assistant, "b")]);
        var view = new AiChatView { Session = session };
        view.ScrollToItem = _ => { };
        var row = (View)((DataTemplateSelector)view.List.ItemTemplate).SelectTemplate(session.Items[1], view.List).CreateContent();
        ((IView)row).Arrange(new Rect(0, 0, 300, 200));
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = 100, VerticalOffset = 100, LastVisibleItemIndex = 1 });

        ((IView)row).Arrange(new Rect(0, 0, 300, 195));
        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = -5, VerticalOffset = 95, LastVisibleItemIndex = 1 });
        Assert.True(view.Follow.IsFollowing);

        view.List.SendScrolled(new ItemsViewScrolledEventArgs { VerticalDelta = -15, VerticalOffset = 80, LastVisibleItemIndex = 1 });
        Assert.False(view.Follow.IsFollowing);
    }

    [Fact]
    public void Layout_explains_only_as_much_as_rows_shrank()
    {
        var follow = new FollowEnd();
        follow.OnRowShrank(5);
        follow.OnScrolled(-3, 497, 3, 4, viewport: 400);
        follow.OnScrolled(-2.5, 494.5, 3, 4, viewport: 400);
        Assert.True(follow.IsFollowing);

        follow.OnScrolled(-1.5, 493, 3, 4, viewport: 400);
        Assert.False(follow.IsFollowing);
    }

    [Fact]
    public void A_scroll_down_forgets_old_shrinks()
    {
        var follow = new FollowEnd();
        follow.OnRowShrank(50);
        follow.OnScrolled(10, 510, 3, 4, viewport: 400);
        follow.OnScrolled(-20, 490, 3, 4, viewport: 400);

        Assert.False(follow.IsFollowing);
    }

    [Fact]
    public void Follows_again_back_at_the_end()
    {
        var follow = new FollowEnd();
        follow.OnScrolled(500, 500, 3, 4, viewport: 100);
        follow.OnScrolled(-200, 300, 2, 4, viewport: 100);
        Assert.False(follow.IsFollowing);

        follow.OnScrolled(160, 460, 2, 4, viewport: 100);
        Assert.False(follow.IsFollowing);
        follow.OnScrolled(-20, 440, 3, 4, viewport: 100);
        follow.OnScrolled(1, 441, 3, 4, viewport: 100);
        Assert.False(follow.IsFollowing);
        follow.OnScrolled(19, 460, 3, 4, viewport: 100);
        Assert.True(follow.IsFollowing);

        follow.OnScrolled(-160, 300, 3, 4, viewport: 100);
        Assert.False(follow.IsFollowing);
        follow.Follow();
        Assert.True(follow.IsFollowing);
        follow.OnScrolled(10, 10, 0, 1, viewport: 1000);
        Assert.True(follow.IsFollowing);
    }
}
