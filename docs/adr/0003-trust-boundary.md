# ADR-003: Trust boundary

**Status:** Proposed. Confirmed or replaced at Gate G0, after the Phase 0 spikes.

## Context

The mod is open source and anyone can run a Northstar server with it. Ranked results must still be trustworthy.

## Decision

Only servers the project operates hold API keys, so only they can report ranked results. Community servers may run the mod for unranked practice, but the service rejects their results.

Keys are given to each server at launch through server-only configuration. They are never committed to this repository and never shipped inside the published mod.

## Consequences

- Security does not depend on the code being secret, so the whole project can be open source.
- The project must run its own hub and match servers, and rotate a key if it leaks.
- CI runs a secret scan so a key committed by mistake is caught early.
