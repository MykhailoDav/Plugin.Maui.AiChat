using System.ComponentModel;
using Microsoft.Extensions.AI;
using Plugin.Maui.AiChat.Chat;
using Plugin.Maui.AiChat.Tests.TestHelpers;

namespace Plugin.Maui.AiChat.Tests.Chat;

public class TimestampTests
{
    private static readonly DateTimeOffset Now = FixedTimeProvider.Local(2026, 12, 7, 10, 15);

    [Fact]
    public async Task The_session_records_when_the_question_was_sent_and_the_answer_ended()
    {
        var clock = new FixedTimeProvider(Now);
        var session = new AiChatSession(new ScriptedChatClient().RespondText("Hel", "lo"), dispatcher: null, clock);

        await session.SendAsync("Hi");

        Assert.All(session.Messages, message => Assert.Equal(Now, message.CreatedAt));
        Assert.Equal(Now, Assert.IsType<UserMessageItem>(session.Items[0]).CreatedAt);
        Assert.Equal(Now, Assert.IsType<AssistantMessageItem>(session.Items[1]).CreatedAt);
    }

    [Fact]
    public async Task The_session_keeps_the_time_the_service_sent()
    {
        var served = FixedTimeProvider.Local(2026, 12, 7, 10, 14);
        var client = new ScriptedChatClient().Respond(
            new ChatResponseUpdate(ChatRole.Assistant, "Hello") { MessageId = "m", CreatedAt = served });
        var session = new AiChatSession(client, dispatcher: null, new FixedTimeProvider(Now));

        await session.SendAsync("Hi");

        Assert.Equal(served, session.Messages[1].CreatedAt);
        Assert.Equal(served, Assert.IsType<AssistantMessageItem>(session.Items[1]).CreatedAt);
    }

    [Fact]
    public void Loaded_messages_keep_their_times_and_get_none_added()
    {
        var sent = FixedTimeProvider.Local(2026, 12, 1, 9, 0);
        var session = new AiChatSession(new ScriptedChatClient(), dispatcher: null, new FixedTimeProvider(Now));

        session.Load(
        [
            new ChatMessage(ChatRole.User, "Hi") { CreatedAt = sent },
            new ChatMessage(ChatRole.Assistant, "Hello") { CreatedAt = sent },
            new ChatMessage(ChatRole.User, "Old"),
            new ChatMessage(ChatRole.Assistant, "Saved before timestamps"),
        ]);

        Assert.Equal(sent, Assert.IsType<UserMessageItem>(session.Items[0]).CreatedAt);
        Assert.Equal(sent, Assert.IsType<AssistantMessageItem>(session.Items[1]).CreatedAt);
        Assert.Null(Assert.IsType<UserMessageItem>(session.Items[2]).CreatedAt);
        Assert.Null(Assert.IsType<AssistantMessageItem>(session.Items[3]).CreatedAt);
    }

    [Fact]
    public void A_streamed_answer_is_stamped_when_it_ends_unless_it_has_a_time()
    {
        var clock = new FixedTimeProvider(Now);
        var builder = new ChatItemBuilder(clock);
        var served = FixedTimeProvider.Local(2026, 12, 7, 10, 0);
        builder.ApplyUpdate(new ChatResponseUpdate(ChatRole.Assistant, [new TextReasoningContent("Hmm")]) { MessageId = "a" });
        builder.ApplyUpdate(new ChatResponseUpdate(ChatRole.Assistant, "Hello") { MessageId = "a" });
        builder.ApplyUpdate(new ChatResponseUpdate(ChatRole.Assistant, "Again") { MessageId = "b", CreatedAt = served });

        clock.Now = Now.AddMinutes(1);
        builder.End(AiChatResponseStatus.Completed, null);

        // The reasoning stopped streaming when the answer began, and only answers show their time.
        Assert.Null(((StreamedTextItem)builder.Items[0]).CreatedAt);
        Assert.Equal(Now.AddMinutes(1), ((StreamedTextItem)builder.Items[1]).CreatedAt);
        Assert.Equal(served, ((StreamedTextItem)builder.Items[2]).CreatedAt);

        clock.Now = Now.AddMinutes(2);
        builder.End(AiChatResponseStatus.Completed, null);
        Assert.Equal(Now.AddMinutes(1), ((StreamedTextItem)builder.Items[1]).CreatedAt);
    }

    [Fact]
    public void An_answer_raises_a_change_only_when_its_time_changes()
    {
        var answer = new AssistantMessageItem("Hello", null, isStreaming: false);
        var raised = new List<string?>();
        ((INotifyPropertyChanged)answer).PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        answer.CreatedAt = null;
        answer.CreatedAt = Now;
        answer.CreatedAt = Now;
        answer.CreatedAt = Now.AddMinutes(1);
        answer.CreatedAt = null;

        Assert.Equal(["CreatedAt", "CreatedAt", "CreatedAt"], raised);
    }
}
