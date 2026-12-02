# Blazor Web App Movies

A Blazor Web App for managing a movie catalog. The application demonstrates interactive server-side Blazor components, Entity Framework Core, SQL Server, data annotations, database migrations, and seed data.

## Features

- View a list of movies
- Create new movies
- View movie details
- Edit existing movies
- Delete movies
- Filter the movie list
- Automatic seed data for the Mad Max movie catalog
- Interactive server-side Blazor rendering
- 404 and error pages

## Technology Stack

- **.NET 10** / ASP.NET Core
- **Blazor** with interactive server components
- **Entity Framework Core 10**
- **SQL Server**
- **Razor components**
- **QuickGrid** and the EF Core QuickGrid adapter
- HTML, CSS, and JavaScript

## Project Structure

```text
BlazorWebAppMovies/
├── Components/
│   ├── Layout/           # Shared application layout
│   └── Pages/            # Razor pages and movie CRUD components
├── Data/                 # DbContext and seed data
├── Migrations/           # Entity Framework Core migrations
├── Models/               # Movie entity
├── Properties/           # Launch settings
└── wwwroot/              # Static assets
```

The main pages are located in `Components/Pages/MoviePages`:

- `Index.razor` — movie list and filtering
- `Create.razor` — create a movie
- `Details.razor` — display movie details
- `Edit.razor` — update a movie
- `Delete.razor` — confirm movie deletion

## Movie Model

The `Movie` model contains:

| Property | Type | Validation |
| --- | --- | --- |
| `Id` | `int` | Generated primary key |
| `Title` | `string` | Required, 3–60 characters |
| `ReleaseDate` | `DateOnly` | Date value |
| `Genre` | `string` | Required, maximum 30 characters |
| `Price` | `decimal` | Range 0–100, stored as `decimal(18,2)` |
| `Rating` | `string` | Required, maximum 5 characters |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB
- Windows Authentication enabled for the configured SQL Server connection

> The project targets `net10.0` and uses ASP.NET Core 10 package versions.

## Configuration

The default connection string is in `BlazorWebAppMovies/appsettings.json`:

```json
"ConnectionStrings": {
  "BlazorWebAppMoviesContext": "Server=.;Database=BlazorWebAppMoviesContext;Trusted_Connection=True;MultipleActiveResultSets=true;trustservercertificate=true"
}
```

Update this value if your SQL Server instance or authentication method differs. Use environment variables or user secrets instead of committing production credentials.

Example override:

```bash
 dotnet user-secrets init --project BlazorWebAppMovies
 dotnet user-secrets set "ConnectionStrings:BlazorWebAppMoviesContext" "Server=YOUR_SERVER;Database=BlazorWebAppMoviesContext;Trusted_Connection=True;MultipleActiveResultSets=true;trustservercertificate=true" --project BlazorWebAppMovies
```

## Running the Application

Restore dependencies and start the project:

```bash
dotnet restore
dotnet run --project BlazorWebAppMovies
```

Open the HTTPS or HTTP URL printed in the terminal. For launch profiles and ports, see:

```text
BlazorWebAppMovies/Properties/launchSettings.json
```

## Database Setup

Create or update the database using the Entity Framework Core CLI:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project BlazorWebAppMovies
```

At startup, `SeedData.Initialize` creates five Mad Max records only when the `Movie` table is empty.

To add a migration after changing the model:

```bash
dotnet ef migrations add MigrationName --project BlazorWebAppMovies
 dotnet ef database update --project BlazorWebAppMovies
```

## Building

Build the solution:

```bash
dotnet build BlazorWebAppMovies.slnx
```

Publish the application:

```bash
dotnet publish BlazorWebAppMovies/BlazorWebAppMovies.csproj -c Release
```

## Development Notes

- The application uses `AddDbContextFactory` for EF Core data access.
- Database migrations are stored in `BlazorWebAppMovies/Migrations`.
- Development mode enables Entity Framework migration endpoints.
- Production mode enables HSTS and the standard exception handler.
- Razor components use interactive server rendering.

## License

No license has been specified for this repository. Add a license file before reusing or distributing the project under an explicit open-source license.
