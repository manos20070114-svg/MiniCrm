# MiniCRM – Contacts & Notifications

A small CRM: manage contacts, send them notifications over several channels (Email, SMS, Viber, Webhook), keep a history of every send, and see metrics on a dashboard.

- **Backend:** .NET 10 Web API, Clean Architecture, Autofac, EF Core (SQL Server LocalDB), Azure Table Storage, MailKit
- **Frontend:** React 19 + Vite (`minicrm-web/`)
- **Tests:** xUnit (`MiniCrm.Tests/`, 44 tests)

## Solution layout

| Project | Role | Depends on |
|---|---|---|
| `MiniCrm.Domain` | Entities (`Contact`) and enums (`ChannelType`, `NotificationStatus`). No frameworks. | nothing |
| `MiniCrm.Application` | Use cases as vertical slices (one folder per command/query with its handler), DTOs, and the interfaces the outside world must implement (`IContactRepository`, `INotificationRepository`, `INotificationChannel`, `INotificationProvider`, `INotificationProviderFactory`). | Domain |
| `MiniCrm.Infrastructure` | The implementations: EF Core repository, Azure Table history, the 4 channels, providers (SMTP, NotConfigured) and the provider factory. | Application |
| `MiniCrm.Api` | Controllers, exception middleware, configuration, startup. | Application, Infrastructure |
| `MiniCrm.Tests` | Unit tests with hand-written fakes. | Domain, Application, Infrastructure |
| `minicrm-web` | React UI that calls the API. | the API over HTTP |

Each layer registers its own classes in one Autofac module (`ApplicationModule`, `InfrastructureModule`).

## How a notification travels

```
POST /api/notifications
  └─ NotificationsController
       └─ SendNotificationHandler          (Application)
            ├─ loads the contact            → 404 if missing
            ├─ for each requested channel:
            │    INotificationChannel       (Strategy: Email / Sms / Viber / Webhook)
            │      ├─ checks the contact has an email / phone
            │      └─ INotificationProviderFactory.Resolve(channel)   (Factory, reads appsettings)
            │           └─ INotificationProvider.SendAsync            (SmtpEmailProvider, NotConfiguredProvider…)
            └─ saves each result to history  (Azure Table, best effort)
  ← 200 with one result per channel (Succeeded / Failed + reason)
```

## Prerequisites

- .NET 10 SDK
- SQL Server LocalDB (comes with Visual Studio)
- Node.js 20+ (for the frontend)
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) (Azure Storage emulator), for the notification history:
  `npm install -g azurite`
- [smtp4dev](https://github.com/rnwood/smtp4dev) (fake SMTP server with a web inbox), for email:
  `dotnet tool install -g Rnwood.Smtp4dev`

## Run it

1. **Database** (first time only), from the solution folder:
   ```
   dotnet ef database update --project MiniCrm.Infrastructure --startup-project MiniCrm.Api
   ```
2. **Azurite** in its own terminal: `azurite --silent --location .azurite`
3. **smtp4dev** in its own terminal: `smtp4dev` (inbox at http://localhost:5000)
4. **API**: run `MiniCrm.Api` from Visual Studio (profile `http`) or `dotnet run --project MiniCrm.Api --launch-profile http`. It listens on http://localhost:5251, and Swagger is at http://localhost:5251/swagger.
5. **Frontend**:
   ```
   cd minicrm-web
   npm install
   npm run dev
   ```
   Open http://localhost:5173. Vite forwards `/api` to the API, so no CORS setup is needed.

## Tests

```
dotnet test MiniCrm.Tests
```

They need no database, Azurite or SMTP server: every outside dependency is replaced by a fake.

## Configuration

`MiniCrm.Api/appsettings.json`:

| Key | Meaning |
|---|---|
| `ConnectionStrings:MiniCrm` (Development file) | SQL Server LocalDB for contacts |
| `ConnectionStrings:Storage` | Azure Table Storage. `UseDevelopmentStorage=true` means Azurite. |
| `Notifications:Providers:<Channel>` | Which provider each channel uses. Today: `Email` → `Smtp`, all others → `None`. |
| `Notifications:Smtp` | Host, Port, UserName, FromAddress, FromName for MailKit. |

**Secrets never go in appsettings or Git.** To use a real mailbox (for example Gmail with an App Password), store the password in User Secrets:

```
dotnet user-secrets --project MiniCrm.Api set "Notifications:Smtp:Password" "<app password>"
```

## API

| Method | Route | Result |
|---|---|---|
| GET | `/api/contacts?page=1&pageSize=10&searchText=` | `{ totalCount, items }` |
| GET | `/api/contacts/{id}` | the contact, or 404 |
| POST | `/api/contacts` | 201 with the new id; 409 if the email exists; 400 if a field is missing |
| PUT | `/api/contacts/{id}` | 204; 404; 409; 400 |
| DELETE | `/api/contacts/{id}` | 204; 404 |
| POST | `/api/notifications` | `{ contactId, channels: ["Email","Sms"], subject?, body }` → 200 with one result per channel |
| GET | `/api/notifications/{contactId}` | history of that contact, newest first; 404 if the contact doesn't exist |
| GET | `/api/metrics` | `{ totalContacts, totalSent, succeeded, failed, byChannel: [{ channel, succeeded, failed }] }` |

Errors come back as ProblemDetails (`status`, `title`, `detail`). Enums travel as strings (`"Email"`, `"Failed"`).

## Known gaps

- Only Email has a real provider. SMS, Viber and Webhook are wired end to end but return `Failed` with "No provider 'None' configured…" until a provider (for example Twilio for SMS) is added and selected in appsettings.
- Metrics read the whole history table. That is fine at this size; see `DECISIONS.md` for what to do when it grows.

See `DECISIONS.md` for the reasoning behind the design.
