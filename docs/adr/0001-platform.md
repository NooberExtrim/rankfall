# ADR-001: Platform

**Status:** Proposed. Confirmed or replaced at Gate G0, after the Phase 0 spikes.

## Context

Rankfall needs server-verified match results and control over who joins a ranked match. Titanfall 2's official servers offer neither for third-party ranked play.

## Options

| Option | What it takes | Verdict |
| --- | --- | --- |
| Northstar mod plus an external ranked service | Squirrel scripts in the SERVER, CLIENT and UI VMs. HTTPS calls from scripts to our service. Matches run on Northstar dedicated servers. | **Chosen** |
| Independent client and servers | Reverse engineer the engine, netcode and authentication, then host our own server binary | Rejected: too costly, with legal and anti-tamper risk |
| Vanilla private matches organised by a Discord bot or web app | Players host private matches and report scores by hand or screenshot | Rejected: no server-verified results and no roster control, so results are easy to fake |

## Decision

Build Rankfall as a Northstar mod plus an external ranked service.

## Consequences

- We depend on Northstar's scripting APIs (HTTP requests, server and client remote calls). Phase 0 spikes S1 to S6 check each one we rely on.
- A Northstar or game update can break the mod, so the mod checks the API version on every response.
