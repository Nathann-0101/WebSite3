namespace MyApi.Models;

public class Usuario 
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    // NUEVOS CAMPOS DE SEGURIDAD
    public string PasswordHash { get; set; } = string.Empty; // Aquí va la contraseña encriptada
    public string Rol { get; set; } = "Usuario"; // Roles: "Admin", "Usuario", "Auditor", etc.
}