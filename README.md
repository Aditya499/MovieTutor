# MovieTutorial

An IMDB-style Movie Database management web application built with the [Serenity Platform](https://serenity.is/) (Serene template, **ASP.NET Core .NET 8.0** + **TypeScript**), following the [Serenity Movie Database Tutorial](https://serenity.is/docs/tutorials/movies/00-introduction).

## Features Implemented

- **Movies (`MovieDB.Movie`)**:
  - Full CRUD interface with `Title`, `Description`, `Storyline`, `Year`, `ReleaseDate`, `Runtime (mins)`, and `Kind` (`Film`, `TV Series`, `Mini Series`).
  - Field-selectable quick search across `All`, `Description`, `Storyline`, and `Year`.
  - Multiple genres per movie via a many-to-many `MovieGenres` linking table (`[LinkingSetRelation]`), comma-separated `GenreListFormatter`, and custom server-side `Genres` quick filter (`MovieListHandler` / `MovieListRequest`).
  - In-memory master/detail cast editing (`MovieCastEditor` & `MovieCastEditDialog`) saved in a single transaction using `[MasterDetailRelation]`.
  - Primary and gallery image uploads (`ImageUploadEditor` & `MultipleImageUploadEditor`).
- **Genres (`MovieDB.Genre`)**:
  - Genre management page with `[LookupScript]` integration and seeded starter genres (`Action`, `Drama`, `Comedy`, `Sci-fi`, `Fantasy`, `Documentary`).
- **People & Filmography (`MovieDB.Person`)**:
  - Person CRUD with `Gender` enum (`Male`, `Female`), computed `FullName` expression, `[LookupScript]`, and primary/gallery image uploads.
  - Dedicated **Movies** tab (`PersonMovieGrid`) inside `PersonDialog` showing movies and characters for the selected actor/actress.

## Project Structure

- `MovieTutorial.sln` — Visual Studio solution file
- `MovieTutorial.Web/` — ASP.NET Core & TypeScript web project
  - `Migrations/DefaultDB/` — FluentMigrator migrations (`MovieTable`, `MovieData`, `MovieKind`, `GenreTable`, `MovieGenres`, `PersonAndMovieCast`, `PersonMovieImages`)
  - `Modules/MovieDB/` — `Movie`, `Genre`, `MovieGenres`, `Person`, `MovieCast`, and `MovieDBNavigation.cs`
  - `appsettings.json` — Database connection strings and upload settings (`App_Data/upload/`)

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or Visual Studio 2022)
- [Node.js & npm](https://nodejs.org/) (used by `tsbuild.js` / `esbuild` for TypeScript bundling)
- SQL Server LocalDB (`(localdb)\MsSqlLocalDB`) or SQL Server (configurable in `MovieTutorial.Web/appsettings.json`)

## Getting Started

1. Clone the repository:
   ```powershell
   git clone https://github.com/Aditya499/MovieTutor.git
   cd MovieTutor
   ```
2. Restore .NET, Sergen, and npm dependencies:
   ```powershell
   cd MovieTutorial.Web
   dotnet restore
   dotnet tool restore
   npm install
   ```
3. Open `MovieTutorial.sln` in Visual Studio 2022 and press **`F5`** / **`Ctrl+F5`**, or run from the CLI:
   ```powershell
   dotnet run --launch-profile Kestrel
   ```
   Migrations run automatically on startup via `DataMigrations`, creating `MovieTutorial_Default_v1` and seeding sample movies, genres, and cast members.
4. Open `http://localhost:5000` and sign in with the default demo credentials:
   - **Username:** `admin`
   - **Password:** `serenity`
