using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Silogik.MAPS.Application;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Application.Services;
using Silogik.MAPS.Domain.Interfaces;
using Silogik.MAPS.Infrastructure;
using Silogik.MAPS.Infrastructure.Persistence.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Inyección de Dependencias de Capas
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// 2. Configuración de JWT (Autenticación)
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});


// ====== INYECCIÓN DE DEPENDENCIAS ======

// Servicios de aplicación
builder.Services.AddScoped<ISolicitudPrestamoService, SolicitudPrestamoService>();
builder.Services.AddScoped<IAprobacionService, AprobacionService>();

// Repositorios (Domain/Application ports)
builder.Services.AddScoped<ISolicitudPrestamoRepository, SolicitudPrestamoRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Silogik.MAPS API", Version = "v1" });

    // Esquema de seguridad (Bearer)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticación JWT usando el esquema Bearer. \r\n\r\n " +
                      "Ingresa la palabra 'Bearer' seguida de un espacio y tu token. \r\n\r\n " +
                      "Ejemplo: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    // Esquema globalmente
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// Definir política CORS
builder.Services.AddCors(options =>
{

    options.AddPolicy("allowAngular",
           policy => policy
               .WithOrigins("http://localhost:4200")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials());

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Activar los Middlewares de Auth
app.UseAuthentication(); //Identifica quién es el usuario
app.UseAuthorization();  //Verifica si tiene permisos

app.UseCors("allowAngular");

app.MapControllers();

app.Run();