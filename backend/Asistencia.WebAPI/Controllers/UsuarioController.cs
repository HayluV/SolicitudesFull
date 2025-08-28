using Microsoft.AspNetCore.Mvc;
using Solicitud.Abstractions.IApplication;
using Solicitud.DTO.Usuario;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Solicitud.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioApplication _uApplication;
        private readonly IConfiguration _config;

        public UsuarioController(IUsuarioApplication uApplication, IConfiguration config)
        {
            _uApplication = uApplication;
            _config = config;
        }

        [HttpPost]
        [Route("SpCreate")]
        public async Task<ActionResult> SpInserta(UsuarioRequest request)
        {
            try
            {
                var result = await _uApplication.SpInsertUsuario(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("SpLogin")]
        public async Task<ActionResult> SpAutenticar(AutenticarRequest request)
        {
            try
            {
                // Ejecuta tu SP de autenticación
                var result = await _uApplication.SpAutenticar(request.Username, request.Password);

                if (result.IsSuccess)
                {
                    //Generar el token
                    var token = GenerateJwtToken(request.Username);

                    // Devolver junto con tu respuesta del SP
                    return Ok(new
                    {
                        result.IsSuccess,
                        result.Message,
                        result.Item,
                        token
                    });
                }

                return Unauthorized(new { result.IsSuccess, result.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private string GenerateJwtToken(string username)
        {
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
