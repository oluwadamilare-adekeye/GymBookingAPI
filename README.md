# Gym Booking API

A RESTful web service for booking gym classes, built with **ASP.NET Core (.NET 10)** for the SD4 Service Oriented Architecture CA2.

Members register and log in to receive a JWT, then book and cancel classes. Admins manage trainers, classes and members.

**Live API (Azure):** https://gymbookingapi-david-ecg6afc7cxcpfxbt.swedencentral-01.azurewebsites.net
(opens the interactive Scalar API docs)

## Features

| Requirement | Implementation |
|---|---|
| CRUD services | Full CRUD on 4 resources: Trainers, Classes, Members, Bookings |
| Identity / authentication | ASP.NET Core Identity + JWT bearer tokens, Admin and User roles; users can only manage their own bookings |
| Persistence and design | EF Core + SQLite, migrations and seed data; repository interfaces separate data access from controllers; DTOs for all requests/responses |
| Deployment | Azure App Service |
| Testing | 11 xUnit + Moq unit tests; Postman collection organised by use case (UC1–UC6) |
| Extras | Scalar interactive API docs with JWT support; pagination and filtering on `GET /api/classes` |

### Business rules
- A class can't be booked when full, or twice by the same member (409)
- A trainer with classes can't be deleted (409)
- A class's capacity can't be reduced below its existing bookings (409)
- Duplicate trainer/member emails are rejected (409)

## Data model
- **Trainer** (1) → (many) **GymClass**
- **GymClass** (1) → (many) **Booking**
- **Member** (1) → (many) **Booking**
- **Member** → optionally linked to one **IdentityUser** (login account) via `UserId`

Design documents (use cases, endpoints, Postman collection) are in [`docs/`](docs/).

## Running locally

**Requires:** .NET 10 SDK

```bash
git clone https://github.com/oluwadamilare-adekeye/GymBookingAPI.git
cd GymBookingAPI
dotnet run --project GymBookingAPI
```

Then open **http://localhost:5068** to use the Scalar API docs.

The SQLite database (`gym.db`) is created automatically on first run: migrations are applied and seed data is inserted (2 trainers, 3 classes, 2 members, 2 bookings).

**Seeded admin account:**
- Email: `admin@gym.ie`
- Password: `Admin123!`

To reset the data, stop the app, delete `GymBookingAPI/gym.db*`, and run it again.

### Using the API
1. `POST /api/auth/login` with the admin account (or `POST /api/auth/register` to create a member)
2. Copy the `token` from the response
3. Send it on other requests as `Authorization: Bearer <token>` (in Scalar: Authentication → Bearer → paste token)

### Filtering and pagination example
```
GET /api/classes?page=1&pageSize=2&trainerId=1&search=hiit&from=2026-12-01&to=2026-12-31
```

## Testing

**Unit tests:**
```bash
dotnet test
```

**Postman:** import `docs/GymBookingAPI.postman_collection.json`. Set the collection variable `baseUrl` to `http://localhost:5068` (or the Azure URL), then run the collection. The login request stores the token automatically. Run against a freshly seeded database for all tests to pass; a second run shows the 409 conflict rules.

**HTTP file:** `GymBookingAPI/GymBookingAPI.http` contains the same scenarios for Rider / VS Code.

## Deployment

Hosted on Azure App Service (Linux, Free F1, Sweden Central). Deployed with:
```bash
dotnet publish GymBookingAPI/GymBookingAPI.csproj -c Release -o publish
tar -a -c -f publish.zip -C publish .
az webapp deploy --resource-group gymbooking-rg --name gymbookingapi-david --src-path publish.zip --type zip
```
Production settings are App Service environment variables, so the production JWT key is not in source control:
- `ConnectionStrings__GymDb` = `Data Source=/home/gym.db` (persistent storage)
- `Jwt__Key` = production signing key
- `ASPNETCORE_ENVIRONMENT` = `Production`

## Notes
- Used AI to clean up my README.md, endpoints.md & use-case.md

## References
- Week 7 & Week 8 SOA labs (Comments API / Movies API exercises), DkIT
- ASP.NET Core Web API tutorial: https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api
- Entity Framework Core: https://learn.microsoft.com/en-us/ef/core/
- ASP.NET Core Identity: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity
- OpenAPI in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview
- Scalar: https://github.com/scalar/scalar
- Azure App Service: https://learn.microsoft.com/en-us/azure/app-service/
- Microsoft.OpenApi advisory: https://github.com/microsoft/OpenAPI.NET/security/advisories/GHSA-v5pm-xwqc-g5wc