using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Plugin.Maui.AiChat.Chat;

/// <summary>
/// One row of the conversation as the view shows it. The MEAI history stays the source of truth; these items are
/// built from its contents and change only on the UI thread.
/// </summary>
internal abstract class ChatItem : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void Raise(PropertyChangedEventArgs args) => PropertyChanged?.Invoke(this, args);
}

internal sealed class UserMessageItem(string text, DateTimeOffset? createdAt = null) : ChatItem
{
    public string Text { get; } = text;

    /// <summary>When the message was sent, if the message says so.</summary>
    public DateTimeOffset? CreatedAt { get; } = createdAt;
}

/// <summary>Text the model streams, appended in place while it arrives.</summary>
internal abstract class StreamedTextItem(string text, object? messageKey, bool isStreaming, DateTimeOffset? createdAt) : ChatItem
{
    private static readonly PropertyChangedEventArgs TextChanged = new(nameof(Text));
    private static readonly PropertyChangedEventArgs IsStreamingChanged = new(nameof(IsStreaming));
    private static readonly PropertyChangedEventArgs CreatedAtChanged = new(nameof(CreatedAt));

    private string _text = text;

    // Get-only: the binding generator writes back through any setter, and only Append may change the text.
    public string Text => _text;

    public bool IsStreaming
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Raise(IsStreamingChanged);
                OnIsStreamingChanged();
            }
        }
    } = isStreaming;

    /// <summary>When the text was written: the message's time, or the end of the response that streamed it.</summary>
    public DateTimeOffset? CreatedAt
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Raise(CreatedAtChanged);
            }
        }
    } = createdAt;

    /// <summary>The message the text belongs to: the update's message id while streaming, the message when loaded.</summary>
    internal object? MessageKey { get; } = messageKey;

    internal void Append(string text)
    {
        _text += text;
        Raise(TextChanged);
    }

    protected abstract void OnIsStreamingChanged();
}

internal sealed class AssistantMessageItem(string text, object? messageKey, bool isStreaming, DateTimeOffset? createdAt = null)
    : StreamedTextItem(text, messageKey, isStreaming, createdAt)
{
    private static readonly PropertyChangedEventArgs IsCompleteChanged = new(nameof(IsComplete));

    public bool IsComplete => !IsStreaming;

    protected override void OnIsStreamingChanged() => Raise(IsCompleteChanged);
}

internal sealed class ReasoningItem(string text, object? messageKey, bool isStreaming, DateTimeOffset? createdAt = null)
    : StreamedTextItem(text, messageKey, isStreaming, createdAt)
{
    private static readonly PropertyChangedEventArgs IsExpandedChanged = new(nameof(IsExpanded));
    private static readonly PropertyChangedEventArgs HeaderChanged = new(nameof(Header));

    public bool IsExpanded
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Raise(IsExpandedChanged);
                Raise(HeaderChanged);
            }
        }
    }

    /// <summary>What the header shows; the view writes it in its language.</summary>
    public ReasoningHeader Header => new(IsExpanded, IsStreaming);

    protected override void OnIsStreamingChanged() => Raise(HeaderChanged);
}

internal readonly record struct ReasoningHeader(bool IsExpanded, bool IsStreaming);

internal enum ToolCallStatus
{
    AwaitingApproval,
    Running,
    Completed,
    Failed,
    Rejected,
    Canceled,
}

internal sealed class ToolCallItem(ToolCallContent call) : ChatItem
{
    private static readonly PropertyChangedEventArgs StatusChanged = new(nameof(Status));
    private static readonly PropertyChangedEventArgs IsAwaitingApprovalChanged = new(nameof(IsAwaitingApproval));
    private static readonly PropertyChangedEventArgs ArgumentLinesChanged = new(nameof(ArgumentLines));

    public string CallId { get; } = call.CallId;

    public string Name { get; } = ToolCallText.NameOf(call);

    public string Arguments { get; } = ToolCallText.ArgumentsOf(call);

    public bool HasArguments => Arguments.Length > 0;

    public ToolCallStatus Status
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Raise(StatusChanged);
                Raise(IsAwaitingApprovalChanged);
                Raise(ArgumentLinesChanged);
            }
        }
    } = ToolCallStatus.Running;

    public bool IsAwaitingApproval => Status == ToolCallStatus.AwaitingApproval;

    /// <summary>All of the arguments while the user decides; two lines otherwise. -1 is "no limit" for a label.</summary>
    public int ArgumentLines => IsAwaitingApproval ? -1 : 2;

    internal ToolApprovalRequestContent? Request { get; set; }

    /// <summary>The user's answer, until it is sent to the model.</summary>
    internal ToolApprovalResponseContent? Response { get; set; }

    internal bool Answer(bool approved)
    {
        if (!IsAwaitingApproval)
        {
            return false;
        }

        Response = Request!.CreateResponse(approved);
        Status = approved ? ToolCallStatus.Running : ToolCallStatus.Rejected;
        return true;
    }
}

internal sealed class ErrorItem(string message, bool canRetry) : ChatItem
{
    private static readonly PropertyChangedEventArgs CanRetryChanged = new(nameof(CanRetry));

    public string Message { get; } = message;

    public bool CanRetry
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                Raise(CanRetryChanged);
            }
        }
    } = canRetry;
}
