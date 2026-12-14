# Session conversations

From the Nuance API OpenAPI description (docs.nuancelabs.ai/openapi.json, info.version "1"). Browser and native-app routes (session token, `st_...`): start, inspect, poll and abandon the one conversation the token was minted for.

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `conversation` | `ISessionConversations.CreateAsync` | `SessionConvTests.CreateAsync_PostsTheRequestWithTheSessionToken` |
| GET | `conversation/{id}` | `ISessionConversations.GetAsync` | `SessionConvTests.GetAsync_GetsTheConversation` |
| GET | `conversation/{id}/events` | `ISessionConversations.GetEventsAsync` | `SessionConvTests.GetEventsAsync_SendsAfterAsAQueryParameter` |
| POST | `conversation/{id}/abandon` | `ISessionConversations.AbandonAsync` | `SessionConvTests.AbandonAsync_PostsAnEmptyBodyWithContentLengthZero` |
