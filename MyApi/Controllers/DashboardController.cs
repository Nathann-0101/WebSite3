using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        // Filtro de Seguridad Criptográfica JWT
        [Authorize]
        [HttpGet("datos-seguros")]
        public IActionResult GetDatosSeguros()
        {
            // Retorna un objeto JSON corporativo puro alineado al Frontend
            return Ok(new { 
                mensaje = "¡Conexión autorizada con éxito mediante cifrado simétrico!", 
                solicitante = "Clase: DashboardController (Hereda de ControllerBase)",
                nivelAcceso = "Usuario Autenticado - Rol Comercial Estándar"
            });
        }
    }
}