using Microsoft.EntityFrameworkCore;
using Rent.API.Database;
using Rent.API.Repositories;
using Rent.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// dependency injection
builder.Services.AddScoped<IOwnersService, OwnersService>();
builder.Services.AddScoped<IOwnersRepository, OwnersRepository>();

builder.Services.AddDbContext<RentDbContext>(options =>
        options.UseNpgsql("Host=localhost;Port=5432;Database=rent_db;Username=admin;Password=passwd;")
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    //var dbContext = app.Services.GetRequiredService<RentDbContext>();

    //SeedDatabase(dbContext);

    app.UseSwagger();
    app.UseSwaggerUI();
}

void SeedDatabase(RentDbContext dbContext)
{
    //dbContext.Address.Add(new Rent.API.Models.Address { });
    //dbContext.Address.Add(new Rent.API.Models.Address { });
    //dbContext.Address.Add(new Rent.API.Models.Address { });
    //dbContext.Address.Add(new Rent.API.Models.Address { });
    //dbContext.Owners.Add(new Rent.API.Models.Owner { });
    //dbContext.Owners.Add(new Rent.API.Models.Owner { });
    //dbContext.Owners.Add(new Rent.API.Models.Owner { });
    //dbContext.Owners.Add(new Rent.API.Models.Owner { });
    //dbContext.Homes.Add(new Rent.API.Models.Home { });
    //dbContext.Homes.Add(new Rent.API.Models.Home { });
    //dbContext.Homes.Add(new Rent.API.Models.Home { });
    //dbContext.Homes.Add(new Rent.API.Models.Home { });
    //dbContext.Homes.Add(new Rent.API.Models.Home { });

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
