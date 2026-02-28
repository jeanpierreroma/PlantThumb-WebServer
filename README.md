# PlantThumb Web API

ASP.NET Core Web API backed by PostgreSQL and EF Core. The API is generated from the shape of `ExampleData.json` in this repository.

## Detected data model

The source JSON contains one top-level collection with 78 `Vegetable` records.

- `Vegetable`
  - Scalar fields detected directly from the JSON: `VegetableId`, `VegetableCode`, `CatalogId`, `Name`, `Description`, `ThumbnailImage`, `SeedDepth`, `GerminationSoilTemp`, `DaysToGermination`, `SowIndoors`, `SowOutdoors`, `PhRange`, `GrowingSoilTemp`, `SpacingBeds`, `Watering`, `Light`, `GoodCompanions`, `BadCompanions`, `SowingDescription`, `GrowingDescription`, `HarvestDescription`, `Active`, `Season`, `DaysToHarvestSeeds`, `DaysToHarvestSeedlings`, `HealthBenefits`
  - Additional API/persistence fields: `Id` (`Guid` primary key), `CreatedAt`, `UpdatedAt`
- `Pest`
  - Nested child collection under each vegetable with 108 total records
  - Fields detected from the JSON: `name`, `description`, `symptoms`, `treatment`, `photo`
  - Additional API/persistence fields: `Id` (`Guid` primary key), `VegetableId` foreign key, `CreatedAt`, `UpdatedAt`

Relationship summary:

- `Vegetable` 1-to-many `Pest`

## Project structure

- `PlantThumb.Api`: controllers, middleware, Swagger, health checks, startup configuration
- `PlantThumb.Application`: DTOs, services, validation, paging/query models
- `PlantThumb.Domain`: entities and the original `ExampleData.json`
- `PlantThumb.Infrastructure`: EF Core, PostgreSQL configuration, migrations, seed logic

## Features

- Controllers-based API under `/api/v1`
- CRUD for `vegetables` and `pests`
- Filtering, sorting, and pagination on list endpoints
- FluentValidation for create/update requests
- Swagger/OpenAPI in Development
- `/health` endpoint
- PostgreSQL via EF Core and Npgsql
- Idempotent startup seed from `ExampleData.json`

## Requirements

- .NET SDK 10.0.102 or compatible .NET 10 SDK
- Docker / Docker Compose

## Run locally

1. Start PostgreSQL:

```bash
docker compose up -d
```

2. Restore and build:

```bash
dotnet restore
dotnet build
```

3. Apply migrations:

```bash
dotnet ef database update --project PlantThumb.Infrastructure --startup-project PlantThumb.Api
```

4. Run the API:

```bash
dotnet run --project PlantThumb.Api
```

The API will start on the URLs defined in [`launchSettings.json`](/Users/romanchornyi/Code/RiderProjects/PlantThumb-WebServer/PlantThumb.Api/Properties/launchSettings.json) for Development. On startup, migrations are applied and `ExampleData.json` is seeded idempotently by default in Development.

Swagger UI is available in Development at:

- `http://localhost:5017/swagger`
- `https://localhost:7019/swagger`

Health endpoint:

- `http://localhost:5017/health`

## Configuration

Default local PostgreSQL connection:

```text
Host=localhost;Port=5432;Database=plantthumb;Username=plantthumb;Password=plantthumb
```

Override with environment variables:

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=plantthumb;Username=plantthumb;Password=plantthumb"
export Seeding__Enabled=true
export Seeding__DataFilePath=ExampleData.json
```

## API examples

Vegetables:

- `GET /api/v1/vegetables?page=1&pageSize=20&sort=name&filter=pepper`
- `GET /api/v1/vegetables/{id}`
- `POST /api/v1/vegetables`
- `PUT /api/v1/vegetables/{id}`
- `DELETE /api/v1/vegetables/{id}`

Supported vegetable sort fields:

- `name`
- `vegetableCode`
- `catalogId`
- `daysToGermination`
- `daysToHarvestSeeds`
- `daysToHarvestSeedlings`
- `createdAt`
- `updatedAt`

Prefix with `-` for descending order, for example `sort=-name`.

Pests:

- `GET /api/v1/pests?page=1&pageSize=20&sort=name&filter=thrips`
- `GET /api/v1/pests?vegetableId={vegetableId}`
- `GET /api/v1/pests/{id}`
- `POST /api/v1/pests`
- `PUT /api/v1/pests/{id}`
- `DELETE /api/v1/pests/{id}`

Supported pest sort fields:

- `name`
- `vegetableName`
- `createdAt`
- `updatedAt`

## Migrations

To create a new migration after schema changes:

```bash
dotnet ef migrations add <MigrationName> --project PlantThumb.Infrastructure --startup-project PlantThumb.Api --output-dir Persistence/Migrations
```
