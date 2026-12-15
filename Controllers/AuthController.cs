using ApiPersonas.Models;
using ApiPersonas.Repositories;
using ApiPersonas.services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPersonas.Controllers
{
		[Route("[controller]")]
		[ApiController]
		public class AuthController : ControllerBase
		{
				private readonly IUsuarioRepository _repositories;
				private readonly IJwtService _jwtService;

				public AuthController(IUsuarioRepository repositories, IJwtService jwtService)
				{
						_repositories = repositories;
						_jwtService = jwtService;
				}

				[HttpPost("login")]
				public async Task<IActionResult> Login([FromBody] GetUsuario user)
				{
						try
						{
								if (user is null ||
										string.IsNullOrWhiteSpace(user.Nombre) ||
										string.IsNullOrWhiteSpace(user.Pass))
								{
										return BadRequest(new { Mensaje = "Por favor, ingrese todos los datos" });
								}

								long? idUser = await _repositories.GetByNombreAsync(user.Nombre);
								if (idUser is null or 0)
								{
										return Unauthorized(new { Mensaje = "Nombre o contrasena incorrectos" });
								}

								string? hashPass = await _repositories.GetPassAsync(idUser.Value);
								if (string.IsNullOrEmpty(hashPass) || !Encoder.VerifyPassword(user.Pass, hashPass))
								{
										return Unauthorized(new { Mensaje = "Nombre o contrasena incorrectos" });
								}

								var sendUser = new SendUsuario(idUser.Value, user.Nombre);
								var token = _jwtService.GenerateToken(sendUser);
								return Ok(new { token, usuario = sendUser });
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				//mandar login
				[HttpGet("/")]
				public IActionResult SendLogin()
				{
						//send static files se engarga de wwwroot/
						return Redirect("/auth/login.html");
				}
		}
}