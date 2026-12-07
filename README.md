# ReadMore Books

A .NET 10 console application that uses Entity Framework Core with SQL Server to model the inventory for the ReadMore Books bookstore.

## Requirements

- .NET 10 SDK
- SQL Server accessible through the configured connection string
- SQL Server trusted authentication enabled for the current Windows user

## Database configuration

The application uses this connection string in `EF core-1/Program.cs`:

```text
Server=.;Database=ReadMoreBooksConventionsDb;Trusted_Connection=True;TrustServerCertificate=True
```

Change `DefaultConnection` if SQL Server is running on another server or instance.

## Domain model

- **Book**: title, ISBN, price, page count, publication year, and stock status.
- **Author**: first name, last name, email, biography, and date of birth.
- **Category**: name, description, and active status.

Books can have multiple authors and categories. Authors and categories can be associated with multiple books. These relationships are discovered by EF Core conventions through collection navigation properties.

## Project structure

```text
EF core-1/
├── Data/
│   └── BookstoreContext.cs
├── Models/
│   ├── Author.cs
│   ├── Book.cs
│   └── Category.cs
├── EF core-1.csproj
└── Program.cs
```

`BookstoreContext` contains the `DbSet` properties and does not use `OnModelCreating` or Fluent API configuration.

## Run the application

From the repository root:

```powershell
dotnet restore "EF core-1\EF core-1.csproj"
dotnet run --project "EF core-1\EF core-1.csproj"
```

On startup, `EnsureCreatedAsync()` creates the database and schema if they do not already exist. The application then prints a confirmation message.

## Package

- `Microsoft.EntityFrameworkCore.SqlServer` 10.0.0
