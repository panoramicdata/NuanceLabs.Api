# Implementing endpoints

This is the contract for adding Nuance Labs API operations to NuanceLabs.Api. The `usage` category (`IUsage`,
`Models/Usage/UsageReport`, `NuanceLabsClient.Usage.cs`, `Groups/UsageTests`) is the smallest worked example; copy its
shape.

## Source of truth

- The Nuance API documentation at `https://docs.nuancelabs.ai/` and its OpenAPI description
  (`https://docs.nuancelabs.ai/openapi.json`, `info.version` "1"). Where the two disagree, the page that documents the
  behaviour wins over the schema, and the disagreement goes in the final report of the change.
- `docs/endpoints/<category>.md` lists every documented operation, one row per path and method. When an operation is
  implemented, fill its row: `Client method` = `` `IInterface.Method` ``, `Test` = `` `TestClass.TestMethod` `` of the
  unit test that pins its request. `InventoryTests` checks that each named method exists with the row's verb and path
  (placeholder names ignored), each named test exists, every Refit method appears in a row, and every row of a category
  not in `docs/pending-categories.txt` is filled.
- A category leaves `docs/pending-categories.txt` once every row is filled. All four categories are filled, so the file
  holds only its two comment lines.
- Model only fields the documentation names. Anything else the API sends stays in `AdditionalProperties` (responses) or is
  unknown to the reader (events).

## Two clients, one core

- `NuanceLabsClientBase` holds the pipeline (read-only guard, authentication, empty-body, retry), the Refit settings and the
  error mapping. `NuanceLabsClientOptions` (abstract) holds the settings both clients share, including `IsReadOnly`.
- `NuanceLabsClient` takes `NuanceLabsServerClientOptions` (`ApiKey`, `nk_...`) and exposes `SessionTokens`, `Conversations`
  (`IServerConversations`) and `Usage`. `NuanceLabsSessionClient` takes `NuanceLabsSessionClientOptions` (`SessionToken`,
  `st_...`) and exposes `Conversations` (`ISessionConversations`). Both send `Authorization: Bearer`.
- Interface names are unique across the library (`InventoryTests` matches docs rows by interface short name), so the
  server and session conversation interfaces differ in name even though both clients call their property `Conversations`.

## What you may edit

Each category agent works only in its own files:

- `NuanceLabs.Api/Interfaces/I<Family>.cs`, `NuanceLabs.Api/Models/<Category>/`, `NuanceLabs.Api/NuanceLabsClient.<Category>.cs`
  (or `NuanceLabsSessionClient.<Category>.cs`)
- `NuanceLabs.Api.Test/Groups/<Family>Tests*.cs` and, if needed, `NuanceLabs.Api.Test/Support/<Category>TestKit.cs`
- the rows of `docs/endpoints/<category>.md`, and your category's line in `docs/pending-categories.txt`

Do not edit the core (`NuanceLabsClientBase.cs`, `NuanceLabsClientOptions*.cs`, `NuanceLabsJson.cs`, the exceptions and
error mapper, `Handlers/`, `Serialization/`, the shared models in `Models/*.cs`, the shared test `Support/` files or `Core/`
tests) without asking the lead, saying exactly what and why.

## Layout and naming

- Namespace root `NuanceLabs.Api`. Interfaces in `NuanceLabs.Api.Interfaces`; models in `NuanceLabs.Api.Models.<Category>`
  (`Conversations`, `SessionTokens`, `Usage`, `Errors`), one public type per file. Realtime models are in
  `NuanceLabs.Api.Realtime`.
- One interface per category and client. A client property is `public IUsage Usage => field ??= For<IUsage>();` with an XML
  summary naming the path.
- Shared models: `NuanceLabsObject` (keeps unmodelled properties in `AdditionalProperties`).

## Interface methods

- Refit attribute paths are relative to `https://api.nuancelabs.ai/` (there is no version prefix), with no leading or
  trailing slash: `[Get("conversation/{conversationId}")]`.
- Every method returns `Task` or `Task<T>`, takes a **required** `CancellationToken cancellationToken` last, and has no
  optional parameters (Sonar S2360). Nullable parameters (such as `long? after`) are passed explicitly.
- Path values are escaped as one segment by Refit; never build URLs by hand.
- A POST with no body (`end`, `abandon`) is sent with `Content-Length: 0`, because the API answers 411 otherwise. The
  `EmptyBodyHandler` does this for every client, so an interface method needs nothing extra.
- Never return `HttpResponseMessage` or `ApiResponse<T>`: they bypass the error mapping.
- XML documentation on every public member (`PublicSurfaceTests` enforces it): what the operation does, the verb and path in
  `<c>...</c>`, the documented defaults and limits, and the documented error codes in `<remarks>`.

## Request and response models

- Put `[JsonPropertyName("wire")]` on **every** model property (`ApiSurfaceTests` enforces it). Serialization is snake case
  with nulls omitted.
- Required fields use `required`; everything else is nullable. The documented constraints (`end_user_id`, `persona_id`,
  `end_user_region`, `system_prompt` length, `expressiveness`, `max_session_seconds`) are checked in `init` accessors with
  `Constraints`, so a mistake is an `ArgumentException` naming the property instead of a 4xx after a round trip. The
  regexes use `\A...\z`, never `$`, which would accept a trailing newline. Do not add checks the documentation does not state.
- Response models derive from `NuanceLabsObject`. Event ids are `long` (they are 16-digit integers), timestamps
  `DateTimeOffset?`, lists `IReadOnlyList<T>` defaulting to `[]`.
- Polymorphic events (`SessionEvent`, `RealtimeEvent`) use one `EventCatalog<TEvent>`: the `type` string picks the class, and
  an unknown type or a field of the wrong shape reads as the `Unknown...` event with its raw JSON. Never throw on an event
  the library does not know.

## Realtime models (data channel)

The library does not connect to LiveKit. It models the JSON that crosses the `nuance_live` data topic, so a caller can read
events and write commands with types. Each model below was written from one documentation page only, and carries only the
fields that page names.

| Model | Documentation page |
|---|---|
| `SessionStartedEvent`, `SessionDescription`, `InputTranscriptDeltaEvent`, `InputTranscriptDoneEvent`, `OutputTranscriptDeltaEvent`, `OutputAudioDoneEvent`, `DelegationCreatedEvent`, `DelegationInfo`, `QuietStartedEvent`, `QuietEndedEvent`, `ThinkingAppendedEvent`, `InstructionsAppendedEvent`, `CommentaryAppendedEvent`, `InputAudioMutedEvent`, `InputAudioUnmutedEvent`, `SessionUpdatedEvent`, `UsageUpdatedEvent`, `SessionClosedEvent`, `SessionCloseReason`, `ErrorEvent`, `ErrorInfo` | Follow the conversation (`/follow`) |
| `ResponseEvent`, `ResponseEventPayload`, `ResponseState`, `ResponseFailure`, `ResponseItem`, `ResponseContentPart` | Native apps (`/native-apps`) and Tools (`/tools`) |
| `MessagePartEvent`, `MessagePartReassembler` | Native apps (`/native-apps`) and JavaScript SDK reference (`/reference/js-sdk`) |
| `ClockSyncPingEvent`, `ClockSyncPongCommand`, `RealtimeProtocol` | Native apps (`/native-apps`) |
| `InfoEvent` | Native apps (`/native-apps`) |
| `ResponseCreateCommand`, `ResponseCreateOptions`, `ResponseItemCreateCommand`, `ResponseItemInput`, `SessionThinkingAppendCommand`, `SessionInstructionsAppendCommand`, `SessionCommentaryAppendCommand`, `AppendCommand`, `AppendWhileSpeaking`, `SessionOutputAudioInterruptCommand`, `SessionFloorHoldCommand`, `SessionFloorReleaseCommand`, `SessionInputAudioMuteCommand`, `SessionInputAudioUnmuteCommand`, `SessionCloseCommand` | Direct the persona live (`/talk`) |
| `SessionUpdateCommand`, `SessionUpdateOptions` | Direct the persona live (`/talk`) and Tools (`/tools`) |
| `SessionEvent` and its subclasses (queued, preparing, admitted, started, ended) | Follow a conversation (`/reference/api/browser/follow-a-conversation`) |

Rules specific to commands:

- `RealtimeCommand` writes `type` first, then `event_id`. A command with no options is exactly `{"type":"..."}`.
- The three append commands always write `"delegation_id": null` when no delegation id is given, because the documentation
  requires the field.
- A bare `session.floor.hold` sends only `type`; `ends_on_speech` is `bool?` and omitted unless set.
- A packet may not exceed `RealtimeProtocol.MaxSentPacketBytes`; the reader tolerates the documented received size of
  `MaxReceivedPacketBytes` per packet and `MessagePartReassembler` joins larger events sent as `message.part` series.

## Tests (NuanceLabs.Api.Test, xUnit v3 + AwesomeAssertions)

- One test class per interface in `Groups/`, with short names (Windows path limits): `SessionTokensTests`,
  `ServerConvTests`, `SessionConvTests`, `UsageTests`. Realtime tests are in `Realtime/`.
- **Every operation** has a request test asserting the exact method, escaped path, query, body and headers:

  ```csharp
  var call = await TestClient.CaptureAsync((client, ct) => client.Usage.GetAsync(ct), Response);
  call.ShouldBe(HttpMethod.Get, "/usage");
  ```

  `ShouldBe` also checks `Authorization`, `Accept`, `User-Agent`, and `Content-Length: 0` for a body-less POST.
- Every response model has a mapping test asserting **every** modelled field.
- Every write has a read-only refusal test (`ShouldBeRefusedWhenReadOnlyAsync` or the session variant), and every read a
  `ReadWhenReadOnly...` test.
- Every client-side constraint has an accept and a refuse test, including the trailing-newline case for the regexes.
- A regression test is only accepted if it fails without its fix: break the fix, see it fail, restore it.
- Line and branch coverage of the library must be 100%. No skipped tests, no `Thread.Sleep`, no network.
- Throwaway scripts and captured responses go under `temp/` (git-ignored).

## Live verification (NuanceLabs.Api.IntegrationTest)

- The lead runs these, never an agent. Tests use `[Collection(NuanceLabsTestGroup.Name)]` and `NuanceLabsFixture`;
  `fixture.Client` is **read-only**.
- The one live write is the cycle in `WriteCycleLiveTests`: mint a token, create a conversation, get it, poll events once,
  abandon it, and end it in `finally` through the server route. It never joins LiveKit.
- Synthetic data only. Never print, log or commit an API key, a session token or a real response body.

## Code quality

- Zero warnings (`TreatWarningsAsErrors`), XML docs on all public API, file-scoped namespaces, tabs, CRLF. Files written by
  tools may be LF: run `dotnet format whitespace <project>` before building. Write C# with an editor tool, never a shell
  heredoc.
- No em dashes in prose, comments or docs (`PublicSurfaceTests` enforces it).
- Build only the projects you touched, then run the whole unit suite:
  `dotnet test --project NuanceLabs.Api.Test/NuanceLabs.Api.Test.csproj` (exit code 0 = all passed).
