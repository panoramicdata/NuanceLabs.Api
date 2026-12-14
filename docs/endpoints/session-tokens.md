# Session tokens

From the Nuance API OpenAPI description (docs.nuancelabs.ai/openapi.json, info.version "1"). Server routes (API key, `nk_...`). Mints the short-lived `st_...` token a browser or native app uses to start one conversation.

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `session-tokens` | `ISessionTokens.CreateAsync` | `SessionTokensTests.CreateAsync_PostsTheRequestAsSnakeCaseJson` |
