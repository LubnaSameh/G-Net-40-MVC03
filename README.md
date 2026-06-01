# Gym Management System

ASP.NET Core MVC gym management system implemented as a three-layer solution.

## Solution Structure

```text
GymManagementSystem.sln
GymManagementSystem.DAL/  Data Access Layer
GymManagementSystem.BLL/  Business Logic Layer
GymManagementSystem.PL/   Presentation Layer
```

## Layers

| Layer | Contains |
| --- | --- |
| DAL | EF Core entities, `ApplicationDbContext`, repository/unit of work, migrations |
| BLL | DTOs, services, business rules, AutoMapper profile, DI registration |
| PL | MVC controllers, Razor views, ViewModels, Identity login, Bootstrap UI |

## Implemented Modules

- Dashboard statistics
- Identity login/logout
- Member CRUD with required health record data
- Trainer CRUD
- Plan view/edit/activate/deactivate
- Session CRUD with trainer/category dropdowns
- Membership assignment/cancellation
- Session booking/cancellation and attendance marking for ongoing sessions

## Run

The default connection string uses SQL Server Express:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=GymManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
```

If your SQL Server instance is different, update `GymManagementSystem.PL/appsettings.json`.

From the solution folder:

```powershell
dotnet restore
dotnet ef database update --project .\GymManagementSystem.DAL --startup-project .\GymManagementSystem.PL
dotnet run --project .\GymManagementSystem.PL
```

Default login:

```text
admin@gym.com
Admin@123
```

## Notes

- The shared layout, home page, member pages, plan pages, trainer pages, and image/CSS assets were adapted from the provided assignment UI files.
- Member form validation follows the provided ViewModel rules, including Egyptian mobile validation and required health record fields.
- The solution builds on .NET 8.
