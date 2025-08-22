using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using DonorPetsApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавляем контроллеры
builder.Services.AddControllers();

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DonorPets API", Version = "v1" });
});

var app = builder.Build();

// Включаем Swagger (только в Dev-среде)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DonorPets API v1");
    });
}

app.UseAuthorization();
app.MapControllers();

app.Run();
