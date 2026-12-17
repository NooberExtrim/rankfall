# Rankfall

Ranked competitive play for Titanfall 2, built on [Northstar](https://northstar.tf). Two queues, each with its own rank: **Duel** (1v1) and **Capture the Flag** (5v5). Players get Elo-based ratings with placement matches, divisions from Bronze to Champion, and automatic matchmaking.

> **Status:** Phase 0 (spikes). Nothing is playable yet. Phase 0 checks whether Northstar can do what the design needs; see the [Phase 0 milestone](https://github.com/NooberExtrim/rankfall/milestone/1).

## How it works

- **Ranked service** (`service/`): a C# / ASP.NET Core service with PostgreSQL. It holds every ranked rule: queues, matchmaking, ready checks, ratings, seasons and penalties.
- **Northstar mod** (`mods/Rankfall/`): thin Squirrel scripts. On a *hub* server, players queue and wait; on a *match* server, the mod admits only the rostered players and reports the result. The client side shows the ranked menu, the ready check and the post-match screen.
- **Trust:** only servers run by the project hold API keys, so only they can report ranked results. The code is open on purpose: security never depends on it being secret. See [SECURITY.md](SECURITY.md) and [ADR-003](docs/adr/0003-trust-boundary.md).

## Repository layout

```
service/                     C# solution (Rankfall.slnx)
  src/Rankfall.Domain/       entities, value objects, domain services; no dependencies
  src/Rankfall.Application/  use cases, ports (interfaces), DTOs
  src/Rankfall.Infrastructure/  PostgreSQL repositories, clock, outbox
  src/Rankfall.Api/          HTTP endpoints, auth, OpenAPI, composition root
  tests/                     unit, architecture and API tests
  tools/Rankfall.Simulator/  synthetic-player simulation harness
mods/Rankfall/               the Northstar mod (mod.json, Squirrel scripts, resources)
docs/adr/                    architecture decision records
.github/                     CI, Dependabot, mod check script
```

## Building the service

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download) (pinned in `service/global.json`). Later phases also need Docker, for PostgreSQL in integration tests.

```sh
cd service
dotnet build
dotnet test
dotnet run --project src/Rankfall.Api   # then open /health
```

Before pushing, run `dotnet format` so the CI formatting check passes.

## Working on the mod

Requirements: Titanfall 2 with Northstar installed.

Link or copy `mods/Rankfall` into `Titanfall2/R2Northstar/mods/`. Every script must be listed in `mod.json`; CI checks this with:

```sh
python .github/scripts/check_mod.py mods/Rankfall
```

## Contributing

Work happens on branches and lands on `main` through pull requests. CI (service build and tests, formatting, mod check, secret scan) must pass before merging. Design decisions are recorded in [`docs/adr`](docs/adr).

## License

[MIT](LICENSE)
