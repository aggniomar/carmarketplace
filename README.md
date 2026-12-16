# CarMarketplace

A used-car marketplace web application built with ASP.NET Core MVC. Visitors can browse and search listings, registered users can sell and buy cars and download a generated sales contract, and administrators moderate users and listings.

## Features

### Guests
- Browse all car listings with photos (featured cars first)
- Search by keyword (make, model, description, location) and filter by make, price range and year range
- View the details page of any listing
- Register a new account

### Registered users
- Create listings with up to 5 photos (the first photo is the main image)
- Edit their own listings: change details and status, add or remove photos (5 photos maximum)
- Delete their own listings
- "My Listings" page showing their cars and who bought them
- Buy another user's car (you cannot buy your own, a sold car or a suspended car)
- "Bought Cars" page with every purchase
- View and download the sales contract (text file) for a sold car, as buyer or seller

### Administrators
- Dashboard with totals: cars, active, sold, suspended and users
- Manage users: delete a user together with their listings and photos (cars they bought stay marked as sold)
- Manage cars: feature or unfeature, suspend or reactivate, delete
- Edit any listing, including its status

## Tech stack

- .NET 10, ASP.NET Core MVC and Razor Pages
- ASP.NET Core Identity with roles (`Admin`, `User`)
- Entity Framework Core with SQLite
- Bootstrap 5
- PlantUML for the design diagrams

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/aggniomar/carmarketplace.git
cd carmarketplace
dotnet tool restore
dotnet run --launch-profile http
```

Then open http://localhost:5008.

You don't need to set up the database. On startup the app applies the EF Core migrations, which creates `app.db` (SQLite) in the project folder. It then seeds the roles, two demo accounts and ten sample cars with photos. To start over with fresh data, stop the app, delete `app.db` and run it again.

To change the database schema, use the local `dotnet-ef` tool:

```bash
dotnet ef migrations add <Name>
dotnet ef database update
```

## Demo accounts

| Role  | Email                 | Password    |
|-------|-----------------------|-------------|
| Admin | admin@carmarket.com   | `Admin123!` |
| User  | user@test.com         | `User123!`  |

These accounts exist only in the local database created on your machine. Change or remove them in `Data/DbSeeder.cs` before deploying anywhere.

## Project structure

```
CarMarketplace/
├── Areas/Identity/        Customized Identity pages (registration with extra profile fields)
├── Controllers/           HomeController, CarsController, AdminController
├── Data/                  ApplicationDbContext, DbSeeder, EF Core migrations
├── Models/                Car, CarImage, ApplicationUser, CarStatus enum, validation attributes
├── Services/              Contract generator (IContractGeneratorService)
├── ViewModels/            Admin dashboard view model
├── Views/                 Razor views (Home, Cars, Admin, Shared)
├── wwwroot/               CSS, JS, libraries and car photos (images/cars)
├── docs/diagrams/         PlantUML diagrams
├── Program.cs             App configuration, migrations and seeding at startup
└── dotnet-tools.json      Local tools (dotnet-ef)
```

## Documentation

`docs/diagrams` contains PlantUML diagrams of the design:

- `01-class-diagram-after-srp.puml`: class diagram of the domain, controllers and services
- `02-solid-srp-ocp-reel-cible.puml`: how the Single Responsibility and Open/Closed principles are applied, current design vs. target

To render them, use the [PlantUML](https://plantuml.com) CLI, the online server, or a PlantUML extension for your IDE.
