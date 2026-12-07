# Risk register

| Risk | Impact | Likelihood | Mitigation | Owner |
|---|---|---|---|---|
| Short schedule | High | Medium | Keep scope to six stories; protect the release dates | Hakan |
| CI flakiness | Medium | Medium | Retry failed jobs; keep tests deterministic | Beşir |
| Token scope mistakes | Medium | Low | Preflight token scope check; least privilege | Hakan |
| GHCR visibility | Medium | Low | Make the package public after the first push | Hakan |
| Manual tick gaps | Medium | Medium | Keep a regular cadence; backdate commits where possible | Hakan |
| Real personal data exposure | High | Low | Use synthetic data and example addresses | Alihan |
| Tunnel or DNS misconfiguration | Medium | Low | Verify `/health` before adding the public hostname | Hakan |
| Testcontainers unavailable | Medium | Low | Docker is available locally and in CI | Beşir |

The register is reviewed at the end of each iteration.
