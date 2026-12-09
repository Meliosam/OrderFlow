# OrderFlow

Distributed order processing platform built with **.NET 8**, showcasing
CQRS, event-driven architecture, the Outbox pattern, Sagas and full observability.

![CI](https://github.com/Meliosam/OrderFlow/actions/workflows/ci.yml/badge.svg)

> Place an order → pay → reserve stock → confirm, with automatic
> compensation when any step fails.

## Demo
![demo](docs/demo.gif)

## Architecture
![architecture](docs/architecture.png)

| Service    | Responsibility                          |
|------------|-----------------------------------------|
| Orders     | Order lifecycle, saga orchestration     |
| Payments   | Payment processing (simulated gateway)  |
| Inventory  | Stock reservation and release           |

## Tech Stack
- .NET 8, ASP.NET Core Minimal APIs
- CQRS + MediatR, Clean Architecture
- PostgreSQL (write) + Redis (read cache)
- RabbitMQ, Outbox Pattern, idempotent consumers
- Polly (retry, circuit breaker), JWT, rate limiting
- OpenTelemetry, Prometheus, Grafana, Serilog
- xUnit, Testcontainers, GitHub Actions, Docker Compose

## Key Design Decisions
1. **Outbox over dual-write**: events are persisted in the same
   transaction as the order, avoiding lost messages.
2. **Saga with compensation**: no distributed transactions; each step
   has a compensating action.
3. **CQRS**: reads served from Redis, writes through Postgres.
4. **Idempotent consumers**: safe to receive the same message twice.

See [`docs/adr`](docs/adr) for details and trade-offs.

## Getting Started
```bash
git clone https://github.com/<user>/OrderFlow.git
cd OrderFlow
docker compose up --build
```

| Resource    | URL                     |
|-------------|-------------------------|
| Orders API  | http://localhost:5000   |
| Swagger     | http://localhost:5000/swagger |
| RabbitMQ    | http://localhost:15672  |
| Grafana     | http://localhost:3000   |

## Testing
```bash
dotnet test
```
Integration tests use Testcontainers (Docker required).

## Roadmap
- [ ] Kafka implementation as an alternative broker
- [ ] Kubernetes manifests / Helm chart
- [ ] Load tests with k6

## Author
**Gabriel Alves** · [LinkedIn](https://linkedin.com/in/gabriel-alves-423410275) · [GitHub](https://github.com/Meliosam)
