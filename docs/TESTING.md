# Testing

## Unit tests

`NuanceLabs.Api.Test` needs no network and runs in CI on every push and pull request:

```shell
dotnet test --project NuanceLabs.Api.Test/NuanceLabs.Api.Test.csproj
```

Every operation has a test that pins its exact HTTP method, path, query string, headers and body, and one that maps a
response and asserts every field. The realtime models have a test per event and per command. Skipped tests fail the run
(`failSkips`). `InventoryTests` keeps `docs/endpoints/*.md` and the Refit interfaces in step.

Coverage, as CI collects it:

```shell
dotnet build NuanceLabs.Api.Test/NuanceLabs.Api.Test.csproj
./NuanceLabs.Api.Test/bin/Debug/net11.0/NuanceLabs.Api.Test --coverage --coverage-settings "$PWD/coverage.config" --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

(`--coverage-settings` must be an absolute path.) The library is held at 100% line and branch coverage.

## Integration tests

`NuanceLabs.Api.IntegrationTest` runs against the live Nuance Labs API with a real account's server API key. There is no
sandbox, so the account is a production one, and a few tests can spend credits:

```powershell
dotnet user-secrets set NuanceLabs:ApiKey <your API key> --project NuanceLabs.Api.IntegrationTest
dotnet test --project NuanceLabs.Api.IntegrationTest/NuanceLabs.Api.IntegrationTest.csproj
```

- Create the key (`nk_...`) in the Nuance developer dashboard, under a developer account that has accepted the Nuance API
  Developer Agreement.
- `NuanceLabs:BaseUrl` is optional and defaults to `https://api.nuancelabs.ai/`.
- The settings can also be environment variables (`NuanceLabs__ApiKey`). A missing key fails the tests with a message
  naming it; nothing is skipped.
- Never print, log or commit the API key or a session token.

### Which tests spend credits

| Class | Credits |
|---|---|
| `ReadOnlyLiveTests` | None. They read usage, list active conversations, and check that an unknown conversation, a bogus key and an API key on a session route are refused. |
| `WriteCycleLiveTests` | Possibly a few. It mints a session token and creates a conversation, then abandons it at once without joining LiveKit, so no audio or video runs. |

### Safety rules

- The fixture's clients are **read-only** (`IsReadOnly = true`): they refuse every POST before sending it. Only the write
  cycle turns that off.
- The write cycle uses a synthetic persona prompt and the end user id `nuancelabs-api-test`, never real personal data.
  Interactions can be recorded by Nuance under the developer agreement.
- The conversation is ended through the server `end` route in a `finally` block, and the test then lists the active
  conversations to confirm that none of its own remains.

CI does not run the integration tests: that would need a real API key in every build.
