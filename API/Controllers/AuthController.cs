using API.Models.DTOs;
using API.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public AuthController(AuthService service, IValidator<LoginDTO> loginValidator, IValidator<RegistroUsuarioDTO> registroValidator)
        {
            Service = service;
            LoginValidator = loginValidator;
            RegistroValidator = registroValidator;
        }

        public AuthService Service { get; }
        public IValidator<LoginDTO> LoginValidator { get; }
        public IValidator<RegistroUsuarioDTO> RegistroValidator { get; }

        [HttpPost]
        public IActionResult Login(LoginDTO dto)
        {
            try
            {
                var validacion = LoginValidator.Validate(dto);

                if (!validacion.IsValid)
                {
                    var errores = string.Join("\n",
                        validacion.Errors.Select(e => e.ErrorMessage));

                    return BadRequest(errores);
                }

                var result = Service.Login(dto);

                if (result == null)
                    return Unauthorized("Usuario o contrasena incorrectos.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("registrar")]
        public IActionResult Registrar(RegistroUsuarioDTO dto)
        {
            try
            {
                var validacion = RegistroValidator.Validate(dto);

                if (!validacion.IsValid)
                {
                    var errores = string.Join("\n",
                        validacion.Errors.Select(e => e.ErrorMessage));

                    return BadRequest(errores);
                }

                var result = Service.Registrar(dto);

                if (result == null)
                    return BadRequest("El nombre de usuario ya existe.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message );
            }
        }
    }
}
