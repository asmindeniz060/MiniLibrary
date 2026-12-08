using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application;
using MiniLibrary.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<LibraryDbContext>(o => o.UseSqlite("Data Source=library.db"));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();