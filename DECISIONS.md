# Design decisions

Short notes on why MiniCRM is built the way it is. Each entry: the decision, why, and what it costs.

## Architecture

**1. Clean Architecture with four projects (Domain, Application, Infrastructure, Api).**
Business rules don't depend on databases, email libraries or HTTP. Application only knows interfaces; Infrastructure implements them. Cost: more projects and files than a single-project API.

**2. Vertical slices inside Application.**
Each use case has its own folder with its command/query and handler (`Contacts/CreateContact`, `Notifications/SendNotification`, …). Everything about one feature sits together. We did not add MediatR: handlers are plain classes injected into controllers, which is enough at this size.

**3. One Autofac module per layer.**
`ApplicationModule` and `InfrastructureModule` each register their own classes, so `Program.cs` only says "load these modules" and doesn't need to know every class.

**4. Errors are exceptions, turned into HTTP codes in one place.**
Handlers throw `NotFoundException`, `ConflictException` or `ArgumentException`. `ExceptionHandlingMiddleware` maps them to 404 / 409 / 400 with a ProblemDetails body. Anything else is a 500 with a generic message, and the real error goes only to the log.

## Contacts

**5. Email is unique, phone is not.**
Email identifies a person in this CRM and is the main notification address, so a duplicate returns **409 Conflict**. This is enforced twice: the handler checks first (friendly message), and a unique index in SQL Server is the safety net. Phone numbers are often shared (an office line, a family phone), so they may repeat.

**6. Validation lives in the entity.**
`Contact`'s constructor and `Update` refuse an empty first name, last name or email. An invalid contact can't exist in memory, whoever creates it.

**7. Paging is fixed quietly.**
`page < 1` becomes 1, `pageSize < 1` becomes 10, and `pageSize > 100` becomes 100. A bad value from the UI still returns a useful page instead of an error. Results are sorted by first name, last name, then email, so paging is stable.

## Notifications

**8. Strategy for channels, Factory for providers.**
*Channel* = how we reach someone (Email, SMS, Viber, Webhook): it checks the contact has the data that channel needs. *Provider* = which company or technology delivers it (SMTP, Twilio…). The handler loops over `INotificationChannel`s without knowing the details. Each channel asks `INotificationProviderFactory` for its provider. Adding Twilio later means one new provider class plus one line in appsettings, with no change to the handler or the channel.

**9. The provider interface returns a small `ProviderResult(Success, Error)`.**
A provider only answers "did it go out, and if not why". The channel wraps that into the full `NotificationResult` (contact, channel, provider name, time). That keeps providers simple and identical in shape.

**10. The provider is chosen in configuration.**
`Notifications:Providers:Email = "Smtp"`. Switching provider doesn't need a rebuild.

**11. No simulated success.**
A channel without a real provider uses `NotConfiguredProvider`, which always returns **Failed** with a clear reason. The history never claims an SMS was sent when it wasn't.

**12. Missing contact data is a Failed result, not an exception.**
A contact with no phone on the SMS channel gives `Failed: "Contact has no phone number"`. One bad channel must not stop the other channels in the same request.

**13. 200 OK even with partial failures.**
The request itself succeeded: we tried every channel and report each outcome. The body says per channel what happened. Only a missing contact (404) or invalid input (400) fails the whole request.

**14. Notification contracts live in `Application/Notifications`, not `Contracts`.**
The channel and provider interfaces and records are part of the notifications feature, so they sit next to its handlers.

## History and metrics

**15. History in Azure Table Storage.**
Each send result is a row: `PartitionKey = ContactId`, `RowKey = new Guid`. "History of one contact" is then a single-partition query, which is what Table Storage is fastest at. It is cheap, needs no schema, and Azurite emulates it locally. Enums are stored as strings, so rows stay readable and survive enum reordering.

**16. Saving history is best effort.**
If storage is down, the handler logs a warning and still returns the send results. The email already went out; failing the request would make the user resend it.

**17. Metrics are computed on request from the history table.**
`GET /api/metrics` reads every row and counts by status and channel with LINQ. Every channel is always listed (with zeros), so the chart is stable. This is a full table scan, fine for a small CRM. If history grows large, the next step is to keep running counters (for example a small `Metrics` table updated on each save) instead of counting rows each time.

## Configuration and security

**18. Secrets only in User Secrets (or environment variables in production).**
SMTP passwords and API keys never go in `appsettings.json` or Git. `UseDevelopmentStorage=true` is not a secret, so it stays in appsettings.

**19. Enums as strings in JSON.**
`JsonStringEnumConverter` makes the API return `"Email"` instead of `1`. That's easier to read and to use from the frontend. Numbers are still accepted on input.

## Frontend

**20. React + Vite, plain CSS, no UI library.**
Small bundle, nothing to learn besides React itself. The Vite dev proxy forwards `/api` to the API, so there is no CORS setup in development. All HTTP calls go through one `request()` helper that turns ProblemDetails into readable messages.

## Testing

**21. Unit tests with hand-written fakes, no mocking library.**
Fakes (`FakeContactRepository`, `FakeProvider`, `FakeNotificationRepository`…) are small classes you can read. Tests cover entity rules, every handler, every channel, the provider factory and metrics. They need no database, Azurite or SMTP server.
