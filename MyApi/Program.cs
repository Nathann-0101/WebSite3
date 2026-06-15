using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Controllers;
// NUEVAS LIBRERÍAS PARA EL BRAZALETE JWT
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la conexión a la base de datos usando Pomelo
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. CONFIGURACIÓN DEL SISTEMA DE SEGURIDAD JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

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
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization(); // Activa el sistema de permisos/roles

// 3. Controladores y Herramientas de desarrollo
builder.Services.AddControllers();
builder.Services.AddOpenApi(); 

// 4. Configuración de CORS (Esencial para que React se conecte)
builder.Services.AddCors(options => {
    options.AddPolicy("AllowReact", policy => {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// ==========================================
// CONFIGURACIÓN DEL PIPELINE DE PETICIONES (EL ORDEN IMPORTA AQUÍ)
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// A. Habilitar CORS para React primero que nada
app.UseCors("AllowReact");

//   Las compuertas de seguridad (DEBEN ir en este orden exacto)
app.UseAuthentication(); // 1ero: ¿Quién eres? (Valida el Token JWT)
app.UseAuthorization();  // 2do: ¿Tienes permiso de administrador o usuario?

// C. Mapear rutas
app.MapControllers();

app.Run();