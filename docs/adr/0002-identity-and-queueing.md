# ADR-002: Player identity and where queueing happens

**Status:** Proposed. Confirmed or replaced at Gate G0, after the Phase 0 spikes.

## Context

The service must know which account is really behind each request. Northstar's master server proves a player's UID to the game server they join, not to third-party services. A client that calls our API directly could claim any UID.

## Options

| Option | How identity is proven | Verdict |
| --- | --- | --- |
| A. Queue from a hub server | The player joins a Rankfall hub server. The hub (trusted, holds an API key) queues on their behalf using the UID Northstar authenticated. | **Chosen for the MVP** |
| B. Queue from the main menu with a linked token | The player visits a hub once. The hub asks the service for a token and passes it to the client, which stores it with Northstar's Safe IO and sends it on later API calls. | Phase 3, for better UX |
| C. Trust the UID the client sends | None | Rejected: trivially spoofed |

## Decision

Option A for the MVP; option B in Phase 3.

## Consequences

- Players can warm up on the hub while they wait.
- Hub servers become a component the project must run and scale.
- Spike S2 must show that the hub can hand players to the match server automatically.
