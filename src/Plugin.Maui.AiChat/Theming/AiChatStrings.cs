using System.Globalization;

namespace Plugin.Maui.AiChat;

/// <summary>
/// The texts that <see cref="AiChatView"/> and <see cref="MarkdownView"/> show, and how they write dates. The package
/// has English, Spanish, Portuguese, French and German; <see cref="ForCulture"/> picks one. Change a few texts with a
/// <see langword="with"/> expression, or write every text for another language.
/// </summary>
/// <example>
/// <code language="csharp"><![CDATA[
/// chatView.Strings = AiChatStrings.Spanish with { Placeholder = "Pregúntame algo" };
/// ]]></code>
/// </example>
public sealed record AiChatStrings
{
    /// <summary>Gets the English texts. A new <see cref="AiChatStrings"/> starts with them.</summary>
    public static AiChatStrings English { get; } = new();

    /// <summary>Gets the Spanish texts.</summary>
    public static AiChatStrings Spanish { get; } = new()
    {
        Culture = CultureInfo.GetCultureInfo("es"),
        Placeholder = "Mensaje",
        Send = "Enviar",
        Stop = "Detener",
        Copy = "Copiar",
        Copied = "Copiado",
        CopyCode = "Copiar código",
        CopyAnswer = "Copiar respuesta",
        CopyQuestion = "Copiar mensaje",
        Retry = "Reintentar",
        Approve = "Aprobar",
        Reject = "Rechazar",
        Thinking = "Pensando…",
        Thoughts = "Razonamiento",
        ReasoningHint = "Muestra u oculta el razonamiento",
        ToolAwaitingApproval = "Necesita tu aprobación",
        ToolRunning = "Ejecutando…",
        ToolCompleted = "Listo",
        ToolFailed = "Falló",
        ToolRejected = "Rechazado",
        ToolCanceled = "Cancelado",
        Yesterday = "Ayer",
        DateFormat = "d MMM",
        DateWithYearFormat = "d MMM yyyy",
    };

    /// <summary>Gets the Portuguese texts.</summary>
    public static AiChatStrings Portuguese { get; } = new()
    {
        Culture = CultureInfo.GetCultureInfo("pt"),
        Placeholder = "Mensagem",
        Send = "Enviar",
        Stop = "Parar",
        Copy = "Copiar",
        Copied = "Copiado",
        CopyCode = "Copiar código",
        CopyAnswer = "Copiar resposta",
        CopyQuestion = "Copiar mensagem",
        Retry = "Tentar novamente",
        Approve = "Aprovar",
        Reject = "Rejeitar",
        Thinking = "Pensando…",
        Thoughts = "Raciocínio",
        ReasoningHint = "Mostra ou oculta o raciocínio",
        ToolAwaitingApproval = "Precisa da sua aprovação",
        ToolRunning = "Executando…",
        ToolCompleted = "Concluído",
        ToolFailed = "Falhou",
        ToolRejected = "Rejeitado",
        ToolCanceled = "Cancelado",
        Yesterday = "Ontem",
        DateFormat = "d 'de' MMM",
        DateWithYearFormat = "d 'de' MMM 'de' yyyy",
    };

    /// <summary>Gets the French texts.</summary>
    public static AiChatStrings French { get; } = new()
    {
        Culture = CultureInfo.GetCultureInfo("fr"),
        Placeholder = "Message",
        Send = "Envoyer",
        Stop = "Arrêter",
        Copy = "Copier",
        Copied = "Copié",
        CopyCode = "Copier le code",
        CopyAnswer = "Copier la réponse",
        CopyQuestion = "Copier le message",
        Retry = "Réessayer",
        Approve = "Approuver",
        Reject = "Refuser",
        Thinking = "Réflexion…",
        Thoughts = "Réflexion",
        ReasoningHint = "Affiche ou masque la réflexion",
        ToolAwaitingApproval = "Nécessite votre approbation",
        ToolRunning = "En cours…",
        ToolCompleted = "Terminé",
        ToolFailed = "Échec",
        ToolRejected = "Refusé",
        ToolCanceled = "Annulé",
        Yesterday = "Hier",
        DateFormat = "d MMM",
        DateWithYearFormat = "d MMM yyyy",
    };

    /// <summary>Gets the German texts.</summary>
    public static AiChatStrings German { get; } = new()
    {
        Culture = CultureInfo.GetCultureInfo("de"),
        Placeholder = "Nachricht",
        Send = "Senden",
        Stop = "Stoppen",
        Copy = "Kopieren",
        Copied = "Kopiert",
        CopyCode = "Code kopieren",
        CopyAnswer = "Antwort kopieren",
        CopyQuestion = "Nachricht kopieren",
        Retry = "Erneut versuchen",
        Approve = "Genehmigen",
        Reject = "Ablehnen",
        Thinking = "Denkt nach…",
        Thoughts = "Gedanken",
        ReasoningHint = "Blendet die Gedanken ein oder aus",
        ToolAwaitingApproval = "Benötigt deine Zustimmung",
        ToolRunning = "Läuft…",
        ToolCompleted = "Fertig",
        ToolFailed = "Fehlgeschlagen",
        ToolRejected = "Abgelehnt",
        ToolCanceled = "Abgebrochen",
        Yesterday = "Gestern",
        DateFormat = "d. MMM",
        DateWithYearFormat = "d. MMM yyyy",
    };

    /// <summary>Gets the culture that writes times, weekdays and months. The default is English.</summary>
    public CultureInfo Culture { get; init; } = CultureInfo.GetCultureInfo("en");

    /// <summary>Gets the hint in the empty message field.</summary>
    public string Placeholder { get; init; } = "Message";

    /// <summary>Gets the screen reader name of the Send button.</summary>
    public string Send { get; init; } = "Send";

    /// <summary>Gets the screen reader name of the Stop button.</summary>
    public string Stop { get; init; } = "Stop";

    /// <summary>Gets the text of the Copy buttons.</summary>
    public string Copy { get; init; } = "Copy";

    /// <summary>Gets what a Copy button says for a moment after it copies.</summary>
    public string Copied { get; init; } = "Copied";

    /// <summary>Gets the screen reader name of a code block's Copy button.</summary>
    public string CopyCode { get; init; } = "Copy code";

    /// <summary>Gets the screen reader name of an answer's Copy button.</summary>
    public string CopyAnswer { get; init; } = "Copy answer";

    /// <summary>Gets the screen reader name of a user message's Copy button.</summary>
    public string CopyQuestion { get; init; } = "Copy message";

    /// <summary>Gets the text of the button that retries a failed response.</summary>
    public string Retry { get; init; } = "Retry";

    /// <summary>Gets the text of the button that approves a tool call.</summary>
    public string Approve { get; init; } = "Approve";

    /// <summary>Gets the text of the button that rejects a tool call.</summary>
    public string Reject { get; init; } = "Reject";

    /// <summary>Gets the header of the reasoning while the model thinks.</summary>
    public string Thinking { get; init; } = "Thinking…";

    /// <summary>Gets the header of the reasoning once the model has finished thinking.</summary>
    public string Thoughts { get; init; } = "Thoughts";

    /// <summary>Gets the screen reader hint of the reasoning header.</summary>
    public string ReasoningHint { get; init; } = "Shows or hides the reasoning";

    /// <summary>Gets the status of a tool call that waits for Approve or Reject.</summary>
    public string ToolAwaitingApproval { get; init; } = "Needs your approval";

    /// <summary>Gets the status of a tool call in progress.</summary>
    public string ToolRunning { get; init; } = "Running…";

    /// <summary>Gets the status of a tool call that finished.</summary>
    public string ToolCompleted { get; init; } = "Done";

    /// <summary>Gets the status of a tool call that threw.</summary>
    public string ToolFailed { get; init; } = "Failed";

    /// <summary>Gets the status of a tool call the user rejected.</summary>
    public string ToolRejected { get; init; } = "Rejected";

    /// <summary>Gets the status of a tool call that never finished.</summary>
    public string ToolCanceled { get; init; } = "Canceled";

    /// <summary>Gets the word before the time of a message sent yesterday.</summary>
    public string Yesterday { get; init; } = "Yesterday";

    /// <summary>Gets the format of the date of a message from earlier this year, such as "MMM d".</summary>
    public string DateFormat { get; init; } = "MMM d";

    /// <summary>Gets the format of the date of a message from another year, such as "MMM d, yyyy".</summary>
    public string DateWithYearFormat { get; init; } = "MMM d, yyyy";

    /// <summary>
    /// Gets the texts in the language of a culture: English, Spanish, Portuguese, French or German, and English for any
    /// other language.
    /// </summary>
    /// <param name="culture">The culture, such as <see cref="CultureInfo.CurrentUICulture"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="culture"/> is null.</exception>
    public static AiChatStrings ForCulture(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        return culture.TwoLetterISOLanguageName switch
        {
            "es" => Spanish,
            "pt" => Portuguese,
            "fr" => French,
            "de" => German,
            _ => English,
        };
    }
}
