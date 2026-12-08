MiniLibrary

A small Web API built with ASP.NET Core (.NET 10) to practice Clean Architecture, EF Core, Generic Repository and Unit of Work.

Structure
Domain/          → Author, Book
Application/     → IRepository<T>, IUnitOfWork
Infrastructure/  → LibraryDbContext, Repository<T>, UnitOfWork
Controllers/     → AuthorsController, BooksController
Run

dotnet ef database update
dotnet run

Then open /swagger in your browser.
