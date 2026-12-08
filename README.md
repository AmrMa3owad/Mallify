# Mallify

A full-stack e-commerce store built with **ASP.NET Core 10** and **Angular 21**.
It covers the whole shopping flow (browse, search, cart, checkout, order tracking) plus an
admin area for managing products, categories and orders.

The code is brand-neutral: the name, tagline, colours, currency and locale all come from one
configuration section, so the same code can run a store under any name (see
[Use it for your own store](#use-it-for-your-own-store)).

![Home page](docs/screenshots/home.png)

| Catalogue | Product |
| --- | --- |
| ![Catalogue with filters](docs/screenshots/catalog.png) | ![Product details](docs/screenshots/product.png) |

| Cart | Admin dashboard |
| --- | --- |
| ![Cart](docs/screenshots/cart.png) | ![Admin dashboard](docs/screenshots/admin-dashboard.png) |

## Features

**Shoppers**
- Browse by category, search, filter by price and stock, and sort. Every filter is kept in the URL, so results can be bookmarked and shared.
- Product pages with stock status and related products.
- A cart that is saved in the browser, so guests can shop before signing in.
- Sign up, sign in, check out with a delivery address, and pay on delivery.
- Order history with a progress tracker, and cancellation while an order has not been processed yet.

**Administrators**
- Dashboard with revenue, order, product and customer counts, recent orders and low-stock alerts.
- Create, edit, hide and delete products, with a live preview.
- Manage categories. A category that still has products cannot be deleted.
- Move orders through their lifecycle (Placed → Processing → Shipped → Delivered, or Cancelled). Invalid transitions are rejected.

**Under the hood**
- Stock is reserved when an order is placed and returned when it is cancelled.
- Orders keep a copy of each product's name and price, so later catalogue changes never rewrite order history.
- JWT authentication with role-based authorisation and rate-limited sign-in.
- Consistent [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) problem responses for every error.
- Interactive API reference (Scalar/OpenAPI) in development.
- Responsive and accessible UI with a skip link, labels, focus styles and ARIA attributes.
- 57 automated tests: backend unit and integration tests, plus frontend unit tests.

## Tech stack

| Layer | Technology |
| --- | --- |
| API | ASP.NET Core 10 (controllers), EF Core 10, SQLite, JWT bearer auth, OpenAPI + Scalar |
| Web client | Angular 21 (standalone components, signals, zoneless), RxJS, plain CSS |
| Tests | xUnit, NSubstitute, `WebApplicationFactory` (backend); Vitest (frontend) |
| Tooling | Central package management, Docker, GitHub Actions CI |

## Architecture

The backend follows **Clean Architecture**: dependencies point inwards, and the business rules
know nothing about the web or the database.

```
backend/src
├── Store.Domain          Entities and business rules (Product, Order, User…). No dependencies.
├── Store.Application     Use cases (services), DTOs and the interfaces they need (repositories, token service…).
├── Store.Infrastructure  EF Core + SQLite, repositories, password hashing, JWT, seed data.
└── Store.Api             Controllers, authentication, error handling, the composition root.
```

```
Store.Api ──► Store.Infrastructure ──► Store.Application ──► Store.Domain
```

How the SOLID principles show up in the code:

| Principle | Where |
| --- | --- |
| **Single responsibility** | Each class has one job. For example, `OrderService` coordinates a use case, `Order` enforces order rules, `OrderRepository` loads and saves orders, and `GlobalExceptionHandler` turns exceptions into HTTP responses. |
| **Open/closed** | New behaviour plugs in without editing existing code: exceptions map to status codes in one place, EF configurations are discovered automatically, and new icons are one line in `icon.ts`. |
| **Liskov substitution** | Every abstraction can be swapped freely. Tests replace repositories with substitutes and the services keep working unchanged. |
| **Interface segregation** | Small, focused interfaces (`ICurrentUser`, `ITokenService`, `IPasswordHasher`, one repository per aggregate) rather than one large data-access interface. |
| **Dependency inversion** | The Application layer defines the interfaces and Infrastructure implements them. On the frontend, services depend on injectable abstractions such as `BrowserStorage` and `API_BASE_URL` instead of globals. |

The frontend is organised the same way:

```
frontend/src/app
├── core/       Singletons: API clients, auth, cart, branding, storage, notifications, loading state
├── shared/     Reusable components (product card, pagination, badges…), pipes and form helpers
├── layout/     Header and footer
└── features/   One folder per area: home, catalog, cart, checkout, auth, orders, admin
```

Pages load lazily. Data is loaded through one small helper (`createLoader`), so every page
handles loading, error and retry states the same way.

## How it was built

I designed Mallify and made every technical decision: the Clean Architecture layers, the order and stock rules, the security model and the test strategy. I used AI pair programming (Claude Code) to speed up implementation, and I reviewed and tested all of the code. The CI pipeline builds and tests every change.

## Getting started

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js 22.12+](https://nodejs.org/) (Node 24 also works)

### Run it

```bash
# 1. Start the API on http://localhost:5080. The database is created and seeded automatically.
cd backend
dotnet run --project src/Store.Api

# 2. In a second terminal, start the web client on http://localhost:4200
cd frontend
npm install
npm start
```

Open http://localhost:4200. The dev server forwards `/api` requests to the API.
The API reference is at http://localhost:5080/docs.

### Demo accounts

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@example.com` | `Admin123!` |
| Customer | `customer@example.com` | `Customer123!` |

The sign-in page also offers one-click demo sign-in buttons (controlled by `Seed:ShowDemoAccounts`).

### Run the tests

```bash
cd backend && dotnet test             # 27 unit tests + 12 integration tests
cd frontend && npx ng test --watch=false   # 18 unit tests
```

### Run with Docker

The image builds the client and the API together, and the API serves the client.

```bash
docker build -t mallify .
docker run -p 8080:8080 -e Jwt__SigningKey="replace-with-a-long-random-secret-of-32+-chars" -v mallify-data:/data mallify
```

Then open http://localhost:8080.

## Configuration

All settings live in [`backend/src/Store.Api/appsettings.json`](backend/src/Store.Api/appsettings.json).
Any of them can be overridden with environment variables, using `__` between levels
(for example `Brand__Name=Acme`).

| Setting | Purpose |
| --- | --- |
| `Brand:*` | Store name, tagline, description, logo URL, colours, currency and locale. |
| `ConnectionStrings:Store` | SQLite connection string. |
| `Jwt:SigningKey` | **Required in production.** At least 32 characters. Never commit a real key. |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:LifetimeMinutes` | Token settings. |
| `Seed:SampleData` | Fill an empty database with demo categories, products and orders. |
| `Seed:Admin`, `Seed:DemoCustomer` | Accounts created on first start. |
| `Seed:ShowDemoAccounts` | Show the demo sign-in buttons. Turn this off for a real store. |
| `Cors:AllowedOrigins` | Only needed if the client is hosted on a different origin. |
| `RateLimiting:AuthPermitsPerMinute` | Sign-in and registration attempts allowed per IP address per minute. |

## Use it for your own store

Project and namespace names are generic (`Store.*`, `store-web`), so nothing needs renaming in code.

1. Change the `Brand` section in `appsettings.json`:
   ```json
   "Brand": {
     "Name": "Acme Outfitters",
     "Tagline": "Gear for every adventure.",
     "PrimaryColor": "#0f766e",
     "AccentColor": "#f97316",
     "Currency": "EUR",
     "Locale": "de-DE"
   }
   ```
   The client reads these settings at start-up and applies the name, page titles, colours and
   currency formatting everywhere.
2. Replace the sample catalogue in
   [`SampleCatalog.cs`](backend/src/Store.Infrastructure/Persistence/Seeding/SampleCatalog.cs), or set `Seed:SampleData` to `false`.
3. Optionally, replace [`frontend/public/favicon.svg`](frontend/public/favicon.svg) and set `Brand:LogoUrl`.
4. Before going live, change the seeded accounts, turn off `Seed:ShowDemoAccounts`, and set a real `Jwt:SigningKey`.

## Database migrations

```bash
cd backend
dotnet tool restore
dotnet ef migrations add <Name> -p src/Store.Infrastructure -s src/Store.Infrastructure -o Persistence/Migrations
```

Migrations are applied automatically when the API starts.

## API overview

| Method | Route | Access |
| --- | --- | --- |
| `GET` | `/api/brand` | Public |
| `POST` | `/api/auth/register`, `/api/auth/login` | Public (rate limited) |
| `GET` | `/api/auth/me` | Signed in |
| `GET` | `/api/products`, `/api/products/{id}`, `/api/categories` | Public |
| `POST/PUT/DELETE` | `/api/products…`, `/api/categories…` | Admin |
| `POST/GET` | `/api/orders`, `/api/orders/{id}` | Signed in (own orders) |
| `POST` | `/api/orders/{id}/cancel` | Signed in (own orders) |
| `GET` | `/api/admin/orders`, `/api/admin/dashboard` | Admin |
| `PATCH` | `/api/admin/orders/{id}/status` | Admin |
