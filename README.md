# OrderFlow

Distributed order processing platform built with **.NET 8**, showcasing
CQRS, event-driven architecture, the Transactional Outbox pattern, idempotent consumers
and (in progress) Sagas with compensation and full observability.

> Place an order → pay → reserve stock → confirm, with automatic
> compensation when any step fails.

## Demo

### Resilience: no lost orders when the broker is down
Orders are accepted even with RabbitMQ offline. The event waits in the outbox
table and is delivered as soon as the broker comes back.

![resilience demo](docs/Demo.gif)

### Idempotency: duplicate events are ignored
Replaying 4 events that were already processed: the consumer skips every one
and no payment is duplicated (4 orders → 4 payments).

![idempotency](docs/idempotency.png)

## Architecture

```mermaid
flowchart LR
    API[Orders API] -->|"order + event<br/>(same transaction)"| ODB[(Orders DB<br/>outbox_messages)]
    ODB -->|OutboxPublisher| MQ{{RabbitMQ}}
    MQ -->|OrderCreated| PAY[Payments]
    PAY -->|"PaymentApproved<br/>PaymentFailed"| MQ
    MQ -->|PaymentApproved| INV[Inventory]
    INV -->|"StockReserved<br/>StockRejected"| MQ
```

| Service    | Responsibility                                         | Status       |
|------------|--------------------------------------------------------|--------------|
| Orders     | Order lifecycle (CQRS), outbox publisher               | Done         |
| Payments   | Payment processing (simulated gateway), idempotent     | Done         |
| Inventory  | Stock reservation and rejection                        | In progress  |
| Saga       | Order confirmation, cancellation and payment refund    | Planned      |

## Tech Stack

**Implemented**
- .NET 8, ASP.NET Core Minimal APIs
- CQRS + MediatR, Clean Architecture
- PostgreSQL + EF Core (migrations applied on startup)
- RabbitMQ via MassTransit
- Transactional Outbox, idempotent consumers
- Docker Compose

**Planned**
- Saga with compensation
- Redis (read cache), JWT, rate limiting
- Polly (retry, circuit breaker)
- OpenTelemetry, Prometheus, Grafana, Serilog
- xUnit, Testcontainers, GitHub Actions CI

## Key Design Decisions

1. **Outbox over dual-write**: the event is persisted in the same transaction as
   the order, so a broker outage never loses messages.
2. **At-least-once delivery + idempotent consumers**: a message may arrive twice,
   and the consumer makes that harmless (processed-messages table, written in the
   same transaction as the business change).
3. **Saga with compensation** *(in progress)*: no distributed transactions; each
   step has a compensating action (e.g. refund the payment when stock fails).
4. **Database per service**: Orders, Payments and Inventory each own their data
   and talk only through events.

## Getting Started

```bash
git clone https://github.com/Meliosam/OrderFlow.git
cd OrderFlow
docker compose up --build
```

| Resource    | URL                            |
|-------------|--------------------------------|
| Orders API  | http://localhost:5000          |
| Swagger     | http://localhost:5000/swagger  |
| RabbitMQ    | http://localhost:15672 (guest / guest) |

### Try it

`POST /orders` in Swagger:

```json
{
  "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "items": [
    { "productId": "7c9e6679-7425-40de-944b-e07fc1f90ae7", "quantity": 2, "unitPrice": 49.90 }
  ]
}
```

Then follow the events across services:

```bash
docker compose logs -f payments inventory
```

### Reproduce the resilience test

```bash
docker compose stop rabbitmq      # broker down
# create an order in Swagger: still returns 201
docker compose start rabbitmq     # broker back
docker compose logs -f payments   # the payment shows up
```

### Reproduce the idempotency test

```bash
docker compose exec postgres psql -U postgres -d orders -c "UPDATE outbox_messages SET processed_at = NULL;"
docker compose logs --since 5m payments   # "Duplicate event ... Skipping."
```

### Reset everything

```bash
docker compose down -v
docker compose up -d --build
```

### Simulated business rules (for demos)

- Payments are **declined** when the order total is above 10,000.
- Inventory starts with two products: one with 100 units and one with 1 unit,
  to force an out-of-stock rejection.

## Project Status

- [x] Orders service: Clean Architecture, CQRS (MediatR), EF Core, PostgreSQL
- [x] Transactional Outbox + RabbitMQ (MassTransit)
- [x] Idempotent consumers
- [x] Payments service
- [ ] Inventory service (in progress)
- [ ] Saga with compensation
- [ ] Redis cache, JWT, rate limiting
- [ ] Resilience (Polly) and observability (OpenTelemetry, Grafana)
- [ ] Automated tests and CI

## Roadmap
- [ ] Kafka implementation as an alternative broker
- [ ] Kubernetes manifests / Helm chart
- [ ] Load tests with k6

## Author
**Gabriel Alves** · [LinkedIn](https://linkedin.com/in/gabriel-alves-423410275) · [GitHub](https://github.com/Meliosam)
