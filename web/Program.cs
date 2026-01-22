using Microsoft.EntityFrameworkCore;
using Serilog;
using infra.dbconfig;
using infra.db;
using infra.coingecko;
using aplic.interfaces;
using aplic.service;
using web.middleware;

var builder = WebApplication.CreateBuilder(args);

// CONFIGS LOGGER
Log.Logger = new LoggerConfiguration().MinimumLevel.Warning().WriteTo.Console().WriteTo.File("../logs/logs.log").CreateLogger();
builder.Host.UseSerilog();

// BANCO DE DADOS
builder.Services.AddDbContext<DataPulseDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// DEPENDENCY INJECTION - DI
builder.Services.AddScoped<InterfaceDB, EFCoreDB>();
builder.Services.AddHttpClient<InterfaceCoingecko, Coingecko>(client => {client.BaseAddress = new Uri("https://api.coingecko.com/api/v3/"); client.DefaultRequestHeaders.Add("User-Agent", "MinhaApi/1.0");});
builder.Services.AddScoped<CoingeckoService>();

// CONTROLLER E SWAGGER
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// MIGRATION AO INICIAR
using (var scope = app.Services.CreateScope()) { var db = scope.ServiceProvider.GetRequiredService<DataPulseDbContext>(); db.Database.Migrate();}

// MIDDLEWARES
app.UseMiddleware<MiddlewareException>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();

Log.Warning("Servidor Rodando.");
app.Run();