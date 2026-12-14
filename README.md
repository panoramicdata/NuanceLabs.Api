# NuanceLabs.Api

[![NuGet](https://img.shields.io/nuget/v/NuanceLabs.Api.svg)](https://www.nuget.org/packages/NuanceLabs.Api)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![CI](https://github.com/panoramicdata/NuanceLabs.Api/actions/workflows/ci.yml/badge.svg)](https://github.com/panoramicdata/NuanceLabs.Api/actions/workflows/ci.yml)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/81bd02411fe24f9f84f68732f0b8fd02)](https://app.codacy.com/gh/panoramicdata/NuanceLabs.Api/dashboard)
[![Codacy Coverage](https://app.codacy.com/project/badge/Coverage/81bd02411fe24f9f84f68732f0b8fd02)](https://app.codacy.com/gh/panoramicdata/NuanceLabs.Api/dashboard)

> **Need help with APIs or .NET?** Panoramic Data are experts in APIs and .NET, and we can help with your development. [Contact us](https://www.panoramicdata.com/contact-us) or see our [software services](https://www.panoramicdata.com/services/software).

NuanceLabs.Api is an unofficial, community-maintained client. It is not affiliated with, sponsored or endorsed by Nuance Labs, Inc. "Nuance" and "Nuance Labs" are trademarks of their owner, used here only to say which API the library talks to. Using the Nuance API is subject to the Nuance API Developer Agreement (https://app.nuancelabs.ai/developer-terms), which you accept when you create a developer account; you are responsible for complying with it and with its Acceptable Use Policy. The agreement currently prohibits use by individuals in or residents of Colorado, Connecticut, Illinois and Texas and the province of Quebec, and by anyone under 18; the library does not enforce this. Interactions can be recorded and used by Nuance as the agreement describes, so obtain the notices and consents it requires from your end users and do not send real personal data while testing.

A typed, modern .NET client for the Nuance Labs API (`https://api.nuancelabs.ai/`), the AI avatar company's conversation API at nuancelabs.ai (not Nuance Communications), built on Refit and System.Text.Json. It covers the nine REST operations, and models the JSON of the realtime data channel so you can read events and send commands with types.

Supports .NET 11.0.

## Installation

```shell
dotnet add package NuanceLabs.Api
```

## Quick start

Your server mints a short-lived session token, then hands it to the browser or app that runs the conversation.

```csharp
using NuanceLabs.Api;
using NuanceLabs.Api.Models.SessionTokens;

using var server = new NuanceLabsClient(new NuanceLabsServerClientOptions { ApiKey = apiKey });

var token = await server.SessionTokens.CreateAsync(
	new CreateSessionTokenRequest
	{
		Personality = new PersonalityChoice { PersonaId = PersonaIds.Sam, SystemPrompt = "You are Sam, a friendly receptionist." },
		EndUserId = "user-1234"
	},
	cancellationToken);

Console.WriteLine($"Give the client {token.Token}, valid until {token.ExpiresAt:u}");
```

The client that holds the token starts and follows the conversation:

```csharp
using NuanceLabs.Api;
using NuanceLabs.Api.Models.Conversations;

using var session = new NuanceLabsSessionClient(new NuanceLabsSessionClientOptions { SessionToken = sessionToken });

var conversation = await session.Conversations.CreateAsync(new CreateConversationRequest(), cancellationToken);

long? after = null;
var events = await session.Conversations.GetEventsAsync(conversation.Id, after, cancellationToken);
foreach (var sessionEvent in events.Events)
{
	switch (sessionEvent)
	{
		case StartedSessionEvent started:
			Console.WriteLine($"Started, {started.SecondsRemaining} s remaining");
			break;
		case AdmittedSessionEvent admitted:
			Console.WriteLine($"Join {admitted.LivekitUrl} with the token in the event");
			break;
		case UnknownSessionEvent unknown:
			Console.WriteLine($"New event type {unknown.Type}");
			break;
	}

	after = sessionEvent.Id;
}
```

Every group of operations is a property of the client (`SessionTokens`, `Conversations`, `Usage`) that returns a Refit interface. A client owns its `HttpClient`, is thread-safe and is meant to be long-lived; dispose it when you are done.

## Authentication

Nuance has two kinds of credential, so the library has two clients over one shared core:

| Client | Options | Credential | Routes |
|---|---|---|---|
| `NuanceLabsClient` | `NuanceLabsServerClientOptions` | `ApiKey` (`nk_...`), kept on your server | `SessionTokens`, `Conversations` (list active, transcript, end), `Usage` |
| `NuanceLabsSessionClient` | `NuanceLabsSessionClientOptions` | `SessionToken` (`st_...`), safe to give to one browser or app | `Conversations` (create, get, events, abandon) |

Both send the credential as `Authorization: Bearer ...`, never in the URL. The library does not check the prefix of a key or token. Never put an API key in a browser or app: it can mint tokens and spend your credits.

```csharp
var options = new NuanceLabsServerClientOptions
{
	ApiKey = apiKey,
	UserAgent = "MyApp/1.0",
	Timeout = TimeSpan.FromSeconds(30)
};
```

## Read-only mode

Set `IsReadOnly = true` to have the client refuse, before anything is sent, every request other than a GET or HEAD: minting a token, starting, abandoning or ending a conversation. A refused request raises `NuanceLabsReadOnlyException`.

```csharp
using var readOnly = new NuanceLabsClient(new NuanceLabsServerClientOptions { ApiKey = apiKey, IsReadOnly = true });
var usage = await readOnly.Usage.GetAsync(cancellationToken);
Console.WriteLine($"{usage.Credits?.Remaining} credits left today");
```

## Errors and retries

- A non-success response raises `NuanceLabsApiException`: `StatusCode`, the message (the body's `detail`), `Code` (see `NuanceLabsErrorCodes`), `RequestId`, `RetryAfter`, and the fields some errors add (`Active` and `Limit` on `concurrency_limit`, `RenewsAt` on `credits_spent`, `MaxCharacters` on `prompt_too_long`, and `SafetyError` for a safety refusal).
- Redirects are raised as `NuanceLabsApiException`, not followed, so the credential never travels to another host.
- 429 and 503 are retried for any verb, honouring `Retry-After` and otherwise the body's `retry_after_seconds`, up to `MaxRetryDelay`. A 409 (such as `concurrency_limit`) and every other 4xx are never retried. Other 5xx responses are retried only for idempotent verbs, and connections that could not be established for any verb.
- A request that exceeds `Timeout` raises `TimeoutException`; cancellation raises `OperationCanceledException`.

```csharp
try
{
	await server.Conversations.EndAsync(conversationId, cancellationToken);
}
catch (NuanceLabsApiException exception) when (exception.Code == NuanceLabsErrorCodes.ConcurrencyLimit)
{
	Console.WriteLine($"{exception.Active} of {exception.Limit} conversations are running");
}
```

## Realtime models

The conversation itself runs over LiveKit, and connecting to LiveKit is your job: use a LiveKit client for your platform with the `livekit_url` and `token` from the `admitted` event. This library models the JSON that crosses the `nuance_live` data topic (`RealtimeProtocol.DataTopic`), in `NuanceLabs.Api.Realtime`:

- `RealtimeEvents.Read` turns one packet into a typed `RealtimeEvent` (`SessionStartedEvent`, `OutputTranscriptDeltaEvent`, `ResponseEvent`, `SessionClosedEvent`, and so on). An event it does not know, or one with a field of the wrong shape, reads as `UnknownRealtimeEvent` with its raw JSON.
- `MessagePartReassembler` joins events too large for one packet, which arrive as `message.part` series.
- Command classes (`ResponseCreateCommand`, `SessionFloorHoldCommand`, `SessionCloseCommand`, `ClockSyncPongCommand`, and the others) write the exact JSON to send with `ToJson` or `ToUtf8Json`.

```csharp
using NuanceLabs.Api.Realtime;

var reassembler = new MessagePartReassembler();

// Called for each packet received on the nuance_live topic.
void OnPacket(string json)
{
	switch (reassembler.Accept(json))
	{
		case OutputTranscriptDeltaEvent delta:
			Console.Write(delta.Delta);
			break;
		case ClockSyncPingEvent ping:
			Send(ping.CreatePong(receivedAt: Now(), sentAt: Now()).ToJson());
			break;
	}
}

// Ask the persona to say something, then hold the floor for a while.
Send(new ResponseCreateCommand { Response = new ResponseCreateOptions { Instructions = "Offer the caller a coffee." } }.ToJson());
Send(new SessionFloorHoldCommand { Seconds = 20 }.ToJson());
```

`Send` and `Now` stand for your LiveKit publish call and your clock. A packet you send must stay under `RealtimeProtocol.MaxSentPacketBytes`.

## Client-side validation

Only the documented hard limits are checked when a request model is built, so a mistake is an `ArgumentException` naming the property instead of a 4xx after a round trip: `end_user_id` (1 to 128 letters, digits and `_ . : -`), `persona_id` (a lower-case slug of up to 64 characters), `end_user_region` (`GB` or `US-CA`), `system_prompt` (1 to 64,000 characters), `expressiveness` (0 to 2) and `max_session_seconds` (above zero). Everything else is left to the server.

## Coverage

All nine documented REST operations are implemented.

| Area | Operation | Method |
|---|---|---|
| Session tokens | `POST session-tokens` | `NuanceLabsClient.SessionTokens.CreateAsync` |
| Server conversations | `GET conversations/active` | `NuanceLabsClient.Conversations.ListActiveAsync` |
| | `GET conversation/{id}/transcript` | `NuanceLabsClient.Conversations.GetTranscriptAsync` |
| | `POST conversation/{id}/end` | `NuanceLabsClient.Conversations.EndAsync` |
| Session conversations | `POST conversation` | `NuanceLabsSessionClient.Conversations.CreateAsync` |
| | `GET conversation/{id}` | `NuanceLabsSessionClient.Conversations.GetAsync` |
| | `GET conversation/{id}/events` | `NuanceLabsSessionClient.Conversations.GetEventsAsync` |
| | `POST conversation/{id}/abandon` | `NuanceLabsSessionClient.Conversations.AbandonAsync` |
| Usage | `GET usage` | `NuanceLabsClient.Usage.GetAsync` |

`GetTranscriptAsync` returns `null` until the transcript is ready. The `after` parameter of `GetEventsAsync` is a `long?`: event ids are integers of about sixteen digits.

## Quality

- 100% line and branch coverage by unit tests, which pin every request's method, path, query, headers and body.
- Zero warnings with `TreatWarningsAsErrors`, nullable reference types, and analysed by Codacy.
- The live tests are written but are run by the maintainers against a real account. See [docs/TESTING.md](docs/TESTING.md) to run them against yours, and which of them can spend credits.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Security issues: see [SECURITY.md](SECURITY.md).

## License

MIT. See [LICENSE](LICENSE).
