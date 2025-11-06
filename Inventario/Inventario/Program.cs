using Inventario.Data;
using Inventario.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.File("logs/inventory_log_.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Configurar CORS
builder.Services.AddCors(options =>
{
    // puerto de Angular (4200)
    options.AddPolicy("AllowWebApp", policy =>
    {
        policy.WithOrigins("https://localhost:4200", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configurar Autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"]; // <--- SIN "Settings"
var jwtIssuer = builder.Configuration["Jwt:Issuer"]; // <--- SIN "Settings"
var jwtAudience = builder.Configuration["Jwt:Audience"]; // <--- SIN "Settings"

if (string.IsNullOrEmpty(jwtKey))
{
    throw new InvalidOperationException("Error: 'Jwt:Key' no está configurada en appsettings.json");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer, 
            ValidAudience = jwtAudience, 
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
// TODO: Añadir servicio de Token (ej. builder.Services.AddScoped<ITokenService, TokenService>();)


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Inventario API (Dapper/EF)", Version = "v1" });

    // Configurar Swagger para que use la autenticación JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token.\n\nEjemplo: \"Bearer 12345abcdef\""
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventario API V1");
    });
}
else
{
    // app.UseExceptionHandler("/Error"); // Middleware personalizado
    app.UseHsts();

    app.UseHttpsRedirection();
}

// Usar Serilog para loggear todas las peticiones
app.UseSerilogRequestLogging();



app.UseRouting(); // Importante: El orden importa

// Usar CORS
app.UseCors("AllowWebApp"); // Aplicar la política de CORS

// Usar JWT
app.UseAuthentication(); // 1. Verifica quién eres (Autenticación)
app.UseAuthorization();  // 2. Verifica qué puedes hacer (Autorización)

app.MapControllers();

Log.Information("Iniciando la aplicación...");
app.Run();