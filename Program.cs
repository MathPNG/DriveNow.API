using DriveNow.API.Data;
using DriveNow.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers + evitar loop infinito
builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// OpenAPI (necessário pro Scalar funcionar)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Banco
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ViaCEP
builder.Services.AddHttpClient<ViaCepService>(client =>
{     client.BaseAddress = new Uri("https://viacep.com.br/ws/"); 
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Liberado", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Scalar (interface)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("Liberado");

app.UseAuthorization();

app.MapControllers();

app.Run();