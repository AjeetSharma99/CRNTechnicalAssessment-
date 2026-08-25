using System.Text;

using Application.Interfaces;
using Application.Services;

using Infrastructure.Data;
using Infrastructure.Identity;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// =========================================================
// Database
// =========================================================

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// =========================================================
// Dependency Injection
// =========================================================

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();

// =========================================================
// Controllers
// =========================================================

builder.Services.AddControllers();

// =========================================================
// Swagger
// =========================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "CRN Technical Assessment API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new()
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header
    });

    options.AddSecurityRequirement(new()
    {
        [
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }
        ] = Array.Empty<string>()
    });
});

// =========================================================
// JWT Authentication
// =========================================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var configuration = builder.Configuration;

        var jwtKey = configuration["Jwt:Key"];
        var jwtIssuer = configuration["Jwt:Issuer"];
        var jwtAudience = configuration["Jwt:Audience"];

        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing from appsettings.json"
            );
        }

        if (string.IsNullOrWhiteSpace(jwtIssuer))
        {
            throw new InvalidOperationException(
                "Jwt:Issuer is missing from appsettings.json"
            );
        }

        if (string.IsNullOrWhiteSpace(jwtAudience))
        {
            throw new InvalidOperationException(
                "Jwt:Audience is missing from appsettings.json"
            );
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });

// =========================================================
// Authorization
// =========================================================

builder.Services.AddAuthorization();

// =========================================================
// CORS
// =========================================================

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
Console.WriteLine("=================================");
Console.WriteLine("JWT KEY: " + builder.Configuration["Jwt:Key"]);
Console.WriteLine("JWT ISSUER: " + builder.Configuration["Jwt:Issuer"]);
Console.WriteLine("JWT AUDIENCE: " + builder.Configuration["Jwt:Audience"]);
Console.WriteLine("=================================");
var app = builder.Build();

// =========================================================
// Database Initialization
// =========================================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await db.Database.EnsureCreatedAsync();

    // -----------------------------------------------------
    // Admin
    // Username: admin
    // Password: Admin@123
    // -----------------------------------------------------

    var admin = await db.AppUsers
        .SingleOrDefaultAsync(x => x.UserName == "admin");

    if (admin == null)
    {
        db.AppUsers.Add(new AppUser
        {
            UserName = "admin",
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin"
        });
    }

    // -----------------------------------------------------
    // Ajeet
    // Username: ajeet
    // Password: ajeet@123
    // -----------------------------------------------------

    var ajeet = await db.AppUsers
        .SingleOrDefaultAsync(x => x.UserName == "ajeet");

    if (ajeet == null)
    {
        db.AppUsers.Add(new AppUser
        {
            UserName = "ajeet",
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword("ajeet@123"),
            Role = "Admin"
        });
    }

    // -----------------------------------------------------
    // Akhil
    // Username: akhil
    // Password: akhil@123
    // -----------------------------------------------------

    var akhil = await db.AppUsers
        .SingleOrDefaultAsync(x => x.UserName == "akhil");

    if (akhil == null)
    {
        db.AppUsers.Add(new AppUser
        {
            UserName = "akhil",
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword("akhil@123"),
            Role = "user"
        });
    }
    else
    {
        // Fix old/plain-text/incorrect password
        akhil.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword("akhil@123");

        akhil.Role = "user";
    }

    await db.SaveChangesAsync();
}

// =========================================================
// Swagger
// =========================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();

    app.MapGet("/", () =>
        Results.Redirect("/swagger/index.html"));
}

// =========================================================
// Middleware
// =========================================================

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

// =========================================================
// Controllers
// =========================================================

app.MapControllers();

app.Run();

public partial class Program
{
}