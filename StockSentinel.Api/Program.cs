using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using StockSentinel.Api.Data;
using Scalar.AspNetCore;
using StockSentinel.Api.Interfaces;
using StockSentinel.Api.Services;
using StockSentinel.Api.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using StockSentinel.Api.Data.Interceptors;
using StockSentinel.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

TypeAdapterConfig.GlobalSettings.Default
    .IgnoreNullValues(true);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHostedService<StockMonitorWorker>();

builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString!);

builder.Services.AddValidatorsFromAssemblyContaining<StockRequestValidator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true) // Разрешает любой Origin, в том числе null
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:63790";
    options.InstanceName = "StockSentinel_";
});

builder.Services.AddSingleton<UpdateAuditableInterceptor>();

builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    var interceptor = sp.GetRequiredService<UpdateAuditableInterceptor>();
    options.UseNpgsql(connectionString)
        .AddInterceptors(interceptor);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); 
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
    app.MapHealthChecks("/health");
}
app.UseAuthentication();
app.UseAuthorization();
    app.UseCors("AllowAll");

app.MapHub<StockHub>("/stock-hub");
app.MapControllers();
app.Run();