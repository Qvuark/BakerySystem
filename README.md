# BakerySystem

Full-stack bakery ordering system with real-time order management.

Built as a course project to practice: layered architecture, event-driven design, real-time communication, and containerized deployment.

---

## Features

**Customer page**
- Browse product catalog with photos
- Add items to cart, adjust quantities
- Apply promo codes with live discount preview
- Place order — name + phone required
- Order confirmation with estimated ready time

**Staff dashboard**
- Real-time order feed (new orders appear instantly, no refresh)
- Status transitions: New → In Progress → Ready
- Order cancellation with automatic stock return
- Product management: create, edit, upload photos, soft-delete
- Ingredient inventory: current stock, low-stock alerts, supply form
- Audit log: every stock movement with color-coded operation type
- Promo codes: create, track usage, delete

---

## Tech Stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core 9, C# |
| ORM | Entity Framework Core 9 + Npgsql |
| Database | PostgreSQL 16 |
| Event bus | Apache Kafka |
| Real-time | SignalR (WebSocket) |
| Frontend | React 19, TypeScript, Vite, Tailwind CSS v4 |
| Animations | Framer Motion |
| Web server | nginx (production) |
| Containerization | Docker + Docker Compose |
| Testing | xUnit, Moq |
| Logging | Serilog |

---

## Architecture

```
┌─────────────────────────────────────────────┐
│  Browser                                    │
│  React SPA (nginx :3000)                    │
│  /api/* ──────────────────────────────────► │
│  /hubs/* (WebSocket) ─────────────────────► │
└──────────────┬──────────────────────────────┘
               │ nginx proxy
┌──────────────▼──────────────────────────────┐
│  Bakery.Api  (:8080)                        │
│  Controllers → Services → Repositories      │
│       │               │                     │
│  Kafka Producer    EF Core                  │
└───────┬───────────────┬─────────────────────┘
        │               │
┌───────▼──────┐  ┌─────▼──────┐
│    Kafka     │  │ PostgreSQL  │
│  (events)    │  │  (data)     │
└───────┬──────┘  └────────────┘
        │
┌───────▼──────────────────────┐
│  KafkaOrderEventConsumer     │
│  (BackgroundService)         │
│  reads event → SignalR hub   │
│  → pushes to browser         │
└──────────────────────────────┘
```

**Backend layers:**

```
Bakery.Api           — HTTP controllers, middleware, DI wiring
Bakery.Core          — entities, interfaces, services, DTOs, exceptions
Bakery.Infrastructure — EF Core, repositories, Kafka, SignalR hub, migrations
```

---

## Quick Start

**Prerequisites:** Docker + Docker Compose installed.

```bash
git clone <repo-url>
cd BakerySystem
docker compose up --build
```

That's it. First run takes ~2 minutes to build images.

**Subsequent runs (no code changes):**
```bash
docker compose up
```

**Stop:**
```bash
docker compose down
```

**Full reset (wipe database):**
```bash
docker compose down -v
docker compose up --build
```

---

## URLs

| Service | URL |
|---|---|
| Customer page | http://localhost:3000 |
| Staff dashboard | http://localhost:3000/dashboard |
| Swagger UI | http://localhost:5000/swagger |
| Health check | http://localhost:5000/health |
| Kafdrop (Kafka UI) | http://localhost:9000 |

---

## Default Data

On first run the database is seeded with:

- **8 products**: Круасан з маслом, Булочка з корицею, Хліб на заквасці, Чізкейк, Еклер, Макарун, Медовик, Маффін з чорницею
- **12 ingredients** with stock quantities
- **Promo code**: `SAVE10` — 10% discount

---

## API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | /api/products | List products (filter by isAvailable) |
| POST | /api/products | Create product |
| PUT | /api/products/{id} | Update product |
| DELETE | /api/products/{id} | Soft-delete (archive) |
| POST | /api/products/{id}/image | Upload product photo |
| GET | /api/products/{id}/ingredients | Get recipe |
| POST | /api/products/{id}/ingredients | Add/update recipe item |
| GET | /api/ingredients | List ingredients |
| POST | /api/ingredients | Create ingredient |
| GET | /api/inventory/low-stock | Ingredients below min stock |
| POST | /api/inventory/supply | Supply ingredient stock |
| GET | /api/inventory/audit-log | Full inventory movement history |
| POST | /api/orders | Place order |
| GET | /api/orders | List orders (paginated, filterable) |
| GET | /api/orders/{id} | Order detail |
| PATCH | /api/orders/{id}/status | Update order status |
| POST | /api/orders/{id}/cancel | Cancel order |
| GET | /api/promo-codes | List promo codes |
| POST | /api/promo-codes | Create promo code |
| DELETE | /api/promo-codes/{id} | Delete promo code |
| POST | /api/promo-codes/validate | Validate a promo code |

Full interactive docs at `/swagger`.

---

## Running Tests

```bash
cd tests/Bakery.Tests
dotnet test
```

37 unit tests covering: OrderService, ProductService, InventoryService.

---

## Project Structure

```
BakerySystem/
├── src/
│   ├── Bakery.Api/            ASP.NET Core project (controllers, middleware, Program.cs)
│   ├── Bakery.Core/           Domain layer (entities, interfaces, services, DTOs)
│   └── Bakery.Infrastructure/ Data layer (EF Core, Kafka, SignalR, migrations)
├── frontend/                  React + Vite frontend
│   ├── src/
│   │   ├── features/          UI components by domain (customer/, dashboard/)
│   │   ├── pages/             Page-level components
│   │   ├── hooks/             useOrderHub (SignalR), useToast
│   │   └── types/             TypeScript API interfaces
│   ├── nginx.conf             Production nginx config
│   └── Dockerfile
├── tests/
│   └── Bakery.Tests/          xUnit + Moq unit tests
├── Dockerfile                 Backend multi-stage build
└── docker-compose.yml         All services: postgres, kafka, kafdrop, api, frontend
```
