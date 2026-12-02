using EF_core_1.Data;
using Microsoft.EntityFrameworkCore;

const string DefaultConnection =
@"Server=.;Database=ReadMoreBooksConventionsDb;Trusted_Connection=True;TrustServerCertificate=True";
var options = new DbContextOptionsBuilder<BookstoreContext>()
    .UseSqlServer(DefaultConnection)
    .Options;

await using var context = new BookstoreContext(options);
await context.Database.EnsureCreatedAsync();

Console.WriteLine("ReadMore Books database is ready.");
