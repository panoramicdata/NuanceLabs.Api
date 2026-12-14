# Changelog

## Unreleased

## 1.0

Initial release.

- Typed Refit client for the Nuance Labs API (`https://api.nuancelabs.ai/`) on System.Text.Json, covering all nine documented REST operations: session tokens, conversations (create, get, follow events, abandon, list active, transcript, end) and usage.
- Two clients over one core: `NuanceLabsClient` (server API key) and `NuanceLabsSessionClient` (session token). Bearer authentication, never in the URL.
- `IsReadOnly` mode that refuses every request other than a GET or HEAD before it is sent.
- Retries for 429 and 503 (honouring `Retry-After`, else the body's `retry_after_seconds`), other 5xx on idempotent verbs, and connection failures; 409 and other 4xx are never retried. Redirects are raised, not followed.
- `Content-Length: 0` on body-less POSTs, which the API otherwise refuses with 411.
- `NuanceLabsApiException` with the error code, detail, retry delay, request id, concurrency, credit and prompt-length fields, and the typed safety refusal.
- Client-side validation of the documented hard limits (`end_user_id`, `persona_id`, `end_user_region`, `system_prompt`, `expressiveness`, `max_session_seconds`).
- Typed realtime data-channel models in `NuanceLabs.Api.Realtime`: inbound events with a tolerant reader, outbound commands, clock sync and a `message.part` reassembler. The LiveKit transport is not included.
- Live tests are written for the maintainers to run against a real account; this release has been verified by unit tests only.
