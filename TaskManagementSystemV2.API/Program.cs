using Microsoft.EntityFrameworkCore;
using TaskManagementSystemV2.Infrastructure;
using TaskManagementSystemV2.Infrastructure.DataBase;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultSQLConnection"));
});

builder.Services.AddOpenApi();

var app = builder.Build();
var scope = app.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
context.Database.Migrate();

app.UseHttpsRedirection();

app.Run();
