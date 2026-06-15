using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Models;
using MyApi.DTOs;
using MyApi.Data; 
// librerias para el brazalete jwt
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context; 
    private readonly IConfiguration _config; //para leer la clave Jwt:Key desde appsettings.json

    //constructor para recibir (Base de datos y Configuración)
    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // ==========================================
    //  endpoint 1, registro
    // ==========================================
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UsuarioRegistroDto request)
    {
        var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Email == request.Email);
        if (usuarioExiste)
        {
            return BadRequest(new { mensaje = "El correo ya está registrado." });
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var nuevoUsuario = new Usuario
        {
            Nombre = request.Nombre,
            Email = request.Email,
            PasswordHash = passwordHash,
            Rol = "Usuario" 
        };

        _context.Usuarios.Add(nuevoUsuario);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Usuario registrado exitosamente con seguridad BCrypt." });
    }

    // ==========================================
    // End point 2, login con jwt
    // ==========================================
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UsuarioLoginDto request)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (usuario == null)
        {
            return BadRequest(new { mensaje = "El usuario o la contraseña son incorrectos." });
        }

        bool contraseñaCorrecta = BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash);
        if (!contraseñaCorrecta)
        {
            return BadRequest(new { mensaje = "El usuario o la contraseña son incorrectos." });
        }

        // =======================================================
        //fabricacion de jwt
        // =======================================================
        
        // 1. Claims: Los datos del usuario que van dentro del token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol) 
        };

        // 2. Traer la clave secreta y firmar digitalmente el token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 3. Crear la estructura del Token
        var tokenOptions = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8), // El token expira automáticamente en 8 horas
            signingCredentials: creds
        );

        // 4. Convertir toda la matemática en la cadena de texto final (Token)
        var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

        // Devolvemos el mensaje de éxito y el Token JWT para tu frontend de React
        return Ok(new { 
            mensaje = "¡Login exitoso!", 
            token = token 
        });
    }
}