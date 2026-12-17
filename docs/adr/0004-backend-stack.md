# ADR-004: Backend stack

**Status:** Proposed. Confirmed or replaced at Gate G0, after the Phase 0 spikes.

## Decision

C# on .NET 10 (LTS) with ASP.NET Core and PostgreSQL, deployed as one container for the MVP.

## Reasons

- A mature object-oriented and domain-driven design ecosystem, with strong typing.
- Good test tooling: xUnit, NetArchTest for layering rules, Testcontainers for PostgreSQL.
- Cheap hosting: one Linux container with no cloud-vendor lock-in.

Kotlin with Spring, or TypeScript with NestJS, would work equally well. The team should use the language it knows best.

## Consequences

- The service stays on the .NET 10 LTS line; runtime packages are not bumped to newer major versions automatically.
- The SDK version is pinned in `service/global.json`, so local builds and CI use the same compiler.
