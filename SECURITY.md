# Security

## Reporting a vulnerability

Please report security problems privately: open the repository's **Security** tab and choose **Report a vulnerability**. Don't open a public issue for them.

Examples worth reporting: a way to submit or change ranked results without a server API key, a way to join a ranked match you weren't rostered for, or a secret that was committed by mistake.

## Security model

Rankfall is open source on purpose, and nothing depends on the code being secret.

- **Trusted servers only.** Only servers run by the project hold API keys, so only they can report ranked results. Community servers can run the mod for unranked practice, but the service rejects their results ([ADR-003](docs/adr/0003-trust-boundary.md)).
- **Identity comes from Northstar.** Players queue from a hub server, which vouches for the player identity Northstar authenticated. The service never trusts a player ID sent by a game client ([ADR-002](docs/adr/0002-identity-and-queueing.md)).
- **No secrets in the repository.** API keys reach each server at launch through server-only configuration. They are never committed and never shipped in the published mod. CI runs a secret scan on every push and pull request.
