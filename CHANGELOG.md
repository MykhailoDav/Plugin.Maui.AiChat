# Changelog

All notable changes to this package are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `AiChatStrings`, the view's texts and date formats, in English, Spanish, Portuguese, French and German.
  `AiChatView.Strings` and `MarkdownView.Strings` follow the device's language by default; set one of the built-in
  languages or change texts with `with`.
- Copy on the user's messages (`AiChatCopyQuestion`).
- `AiChatView.ShowTimestamps`: questions and answers show when they were sent (`10:15`, `Yesterday 18:40`, `Mon 18:40`,
  `Nov 24`, `Nov 24, 2025`). The session sets `ChatMessage.CreatedAt` on the messages it adds, so saved conversations
  keep the times.
- `AiChatView.InputBackgroundColor`, the background of the message field.
- `AiChatView.InputBorderWidth`, `InputShadow`, `InputMinimumHeight` and `InputCornerRadius`: a message field without
  its line, with a shadow, or as tall and as round as the app's other fields. Send stays centered on the least height.
- `AiChatView.CopyIcon`: the Copy buttons under messages show an icon instead of the text, and still say "Copied" for a
  moment after copying.

### Changed

- **Breaking:** `AiChatView.Placeholder` is `null` by default and then shows `Strings.Placeholder`. The view's texts
  follow the device's language instead of always being English.

## [1.1.0] - 2026-12-11

### Added

- .NET 11 and .NET MAUI 11: the package also targets `net11.0-android`, `net11.0-ios`, `net11.0-maccatalyst`,
  `net11.0-windows10.0.19041.0` and `net11.0`, next to the .NET 10 targets, which are unchanged. On .NET 11 it needs
  Microsoft.Maui.Controls 11.0.0 or later, Android 7.0 (API 24) and Mac Catalyst 17, as .NET 11 itself does.

### Changed

- Markdig 1.6.0.

## [1.0.1] - 2026-11-10

### Fixed

- A dark bar under the last message in apps made from the .NET MAUI template, whose implicit `BoxView` style sets a
  background. The space after the last message, Markdown rules and quote bars now set their own background.

## [1.0.0] - 2026-11-09

The first release.

### Added

- `AiChatSession`, a conversation with any `Microsoft.Extensions.AI` `IChatClient`: streamed answers, `Stop`, `Clear`,
  `Load`, Retry after a failure, the history as `Messages`, `IsBusy` and `ResponseCompleted`. Services that keep the
  conversation (`ConversationId`) get only the new messages.
- Tool calls as cards with their arguments and status, and Approve and Reject for `ApprovalRequiredAIFunction` through
  `FunctionInvokingChatClient`. Sending a message instead of answering rejects the waiting requests.
- Reasoning (`TextReasoningContent`) as a collapsed *Thinking* section.
- `AiChatView`, the chat for a session: Markdown answers, Copy, Send and Stop, an empty view, an accent color, light and
  dark themes, and automation ids for UI tests. It keeps the message field above the keyboard, follows the end of a
  streaming answer and stops following when the user scrolls up.
- `MarkdownView`: CommonMark with pipe tables, strikethrough, task lists and autolinks, as native views. While
  `IsStreaming` is set, unfinished markup renders as if closed and only the blocks that changed are rebuilt. Links open
  only for `http`, `https` and `mailto`.
