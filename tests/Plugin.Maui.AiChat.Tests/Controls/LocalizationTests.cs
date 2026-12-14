using System.Globalization;
using Microsoft.Extensions.AI;
using Plugin.Maui.AiChat.Chat;
using Plugin.Maui.AiChat.Controls;
using Plugin.Maui.AiChat.Markdown;
using Plugin.Maui.AiChat.Tests.TestHelpers;

namespace Plugin.Maui.AiChat.Tests.Controls;

[Collection(nameof(SerialPlatformActions))]
public class LocalizationTests
{
    private static readonly DateTimeOffset Now = FixedTimeProvider.Local(2026, 12, 7, 10, 15);

    private static void Click(Button button) => ((IButtonController)button).SendClicked();

    private static T Row<T>(AiChatView owner, ChatItem item)
        where T : View
    {
        var selector = (DataTemplateSelector)owner.List.ItemTemplate;
        var view = Assert.IsType<T>(selector.SelectTemplate(item, owner.List).CreateContent());
        view.BindingContext = item;
        return view;
    }

    [Fact]
    public void The_view_follows_the_language_of_the_device_when_it_is_created()
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("es-MX");
            var view = new AiChatView();

            Assert.Same(AiChatStrings.Spanish, view.Strings);
            Assert.Equal("Mensaje", view.Input.Editor.Placeholder);
            Assert.Same(AiChatStrings.Spanish, new MarkdownView().Strings);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public void Changing_the_strings_changes_the_field_and_rebuilds_the_rows()
    {
        var view = new AiChatView();
        var template = view.List.ItemTemplate;

        view.Strings = AiChatStrings.Spanish;

        Assert.NotSame(template, view.List.ItemTemplate);
        Assert.Equal("Mensaje", view.Input.Editor.Placeholder);
        Assert.Equal("Enviar", SemanticProperties.GetDescription(view.Input.Button));
        view.Strings = null!;
        Assert.Same(AiChatStrings.Spanish, view.Strings);

        view.Placeholder = "Pregúntale a G5";
        Assert.Equal("Pregúntale a G5", view.Input.Editor.Placeholder);
        view.Strings = AiChatStrings.German;
        Assert.Equal("Pregúntale a G5", view.Input.Editor.Placeholder);

        view.Placeholder = null;
        Assert.Equal("Nachricht", view.Input.Editor.Placeholder);
    }

    [Fact]
    public void Rows_speak_the_language_of_the_view()
    {
        var owner = new AiChatView { Strings = AiChatStrings.Spanish };

        var reasoning = Row<ReasoningView>(owner, new ReasoningItem("…", null, isStreaming: true));
        Assert.Equal("▸ Pensando…", reasoning.Header.Text);
        Assert.Equal("Muestra u oculta el razonamiento", SemanticProperties.GetHint(reasoning.Header));
        Assert.Same(AiChatStrings.Spanish, reasoning.Body.Strings);

        var answer = Row<AssistantMessageView>(owner, new AssistantMessageItem("Hola", null, isStreaming: false));
        Assert.Equal("Copiar", answer.Copy.Button.Text);
        Assert.Equal("Copiar respuesta", SemanticProperties.GetDescription(answer.Copy.Button));
        Assert.Same(AiChatStrings.Spanish, answer.Markdown.Strings);

        var question = Row<UserMessageView>(owner, new UserMessageItem("¿Quién vino?"));
        Assert.Equal("Copiar mensaje", SemanticProperties.GetDescription(question.Copy.Button));

        var error = Row<ErrorView>(owner, new ErrorItem("Boom", canRetry: true));
        Assert.Equal("Reintentar", error.Retry.Text);

        var tool = Row<ToolCallView>(owner, new ToolCallItem(new FunctionCallContent("c", "f")));
        Assert.Equal("Aprobar", tool.Approve.Text);
        Assert.Equal("Rechazar", tool.Reject.Text);
    }

    [Fact]
    public void A_tool_card_names_each_status_in_the_views_language()
    {
        var expected = new Dictionary<ToolCallStatus, string>
        {
            [ToolCallStatus.AwaitingApproval] = "Necesita tu aprobación",
            [ToolCallStatus.Running] = "Ejecutando…",
            [ToolCallStatus.Completed] = "Listo",
            [ToolCallStatus.Failed] = "Falló",
            [ToolCallStatus.Rejected] = "Rechazado",
            [ToolCallStatus.Canceled] = "Cancelado",
        };
        var owner = new AiChatView { Strings = AiChatStrings.Spanish };
        var item = new ToolCallItem(new FunctionCallContent("c", "f"));
        var row = Row<ToolCallView>(owner, item);

        foreach (var (status, text) in expected)
        {
            item.Status = status;
            Assert.Equal(text, row.Status.Text);
        }
    }

    [Fact]
    public void The_question_can_be_copied()
    {
        using var platform = new PlatformActionsScope();
        var row = Row<UserMessageView>(new AiChatView(), new UserMessageItem("Who came by?"));

        Assert.Equal("Copy", row.Copy.Button.Text);
        Click(row.Copy.Button);

        Assert.Equal("Who came by?", Assert.Single(platform.Copied));
        row.BindingContext = null;
        Click(row.Copy.Button);
        Assert.Single(platform.Copied);
    }

    [Fact]
    public void Timestamps_show_only_when_the_view_asks_for_them()
    {
        var owner = new AiChatView { Time = new FixedTimeProvider(Now) };
        var question = Row<UserMessageView>(owner, new UserMessageItem("Hi", FixedTimeProvider.Local(2026, 12, 6, 18, 40)));
        var answer = Row<AssistantMessageView>(owner, new AssistantMessageItem("Hello", null, isStreaming: true));

        Assert.False(question.Time.IsVisible);
        Assert.False(answer.Time.IsVisible);
        Assert.Equal("Yesterday 6:40 PM", question.Time.Text.Replace(' ', ' '));
        Assert.Equal("", answer.Time.Text);

        owner.ShowTimestamps = true;
        ((AssistantMessageItem)answer.BindingContext).CreatedAt = FixedTimeProvider.Local(2026, 12, 7, 9, 5);

        Assert.True(question.Time.IsVisible);
        Assert.True(answer.Time.IsVisible);
        Assert.Equal("9:05 AM", answer.Time.Text.Replace(' ', ' '));
    }

    [Fact]
    public void Code_blocks_copy_in_the_language_of_the_markdown_view()
    {
        var view = new MarkdownView { Text = "```\ncode\n```" };
        Assert.Equal("Copy", ((MarkdownCodeBlock)view.Blocks[0]).CopyButton.Button.Text);

        view.Strings = AiChatStrings.French;

        var code = (MarkdownCodeBlock)view.Blocks[0];
        Assert.Equal("Copier", code.CopyButton.Button.Text);
        Assert.Equal("Copier le code", SemanticProperties.GetDescription(code.CopyButton.Button));
    }

    [Fact]
    public void The_text_converter_writes_nothing_for_another_type_and_does_not_convert_back()
    {
        var converter = new TextConverter<int>(value => value.ToString(CultureInfo.InvariantCulture));

        Assert.Equal("7", converter.Convert(7, typeof(string), null, CultureInfo.InvariantCulture));
        Assert.Equal("", converter.Convert("seven", typeof(string), null, CultureInfo.InvariantCulture));
        Assert.Equal("", converter.Convert(null, typeof(string), null, CultureInfo.InvariantCulture));
        Assert.Throws<NotSupportedException>(() => converter.ConvertBack("7", typeof(int), null, CultureInfo.InvariantCulture));
    }
}
