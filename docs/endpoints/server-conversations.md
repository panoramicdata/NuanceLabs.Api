# Server conversations

From the Nuance API OpenAPI description (docs.nuancelabs.ai/openapi.json, info.version "1"). Server routes (API key, `nk_...`): read transcripts, list and end conversations.

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `conversations/active` | `IServerConversations.ListActiveAsync` | `ServerConvTests.ListActiveAsync_GetsTheActiveConversations` |
| GET | `conversation/{id}/transcript` | `IServerConversations.GetTranscriptAsync` | `ServerConvTests.GetTranscriptAsync_GetsTheTranscript` |
| POST | `conversation/{id}/end` | `IServerConversations.EndAsync` | `ServerConvTests.EndAsync_PostsAnEmptyBodyWithContentLengthZero` |
