using ApiPersonas.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiPersonas.Repositories;
using ApiPersonas.Models;

namespace ApiPersonas.Controllers
{
		[Authorize]
		[Route("[controller]")]
		[ApiController]
		public class UsuarioController : ControllerBase
		{
				private readonly IUsuarioRepository _usuarioRepository;

				public UsuarioController(IUsuarioRepository usuarioRepository)
				{
						_usuarioRepository = usuarioRepository;
				}

				[HttpGet] // GET Usuario/
				public async Task<IActionResult> GetAll()
				{
						try
						{
								return Ok(await _usuarioRepository.GetAllAsync());
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpGet("{id}")] // GET Usuario/{id}
				public async Task<IActionResult> GetById(long id)
				{
						try
						{
								if (id <= 0) return BadRequest(new { Error = "ID invalido" });
								var result = await _usuarioRepository.GetByIdAsync(id);
								if (result == null) return NotFound(new { Error = "Usuario no encontrado" });
								return Ok(result);
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[AllowAnonymous]
				[HttpPost] // POST Usuario/   
				public async Task<IActionResult> Create([FromBody] GetUsuario data)
				{
						try
						{
								if (data is null || string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Pass))
								{
										return BadRequest(new { Error = "Nombre y pass son obligatorios" });
								}

								var existingId = await _usuarioRepository.GetByNombreAsync(data.Nombre);
								if (existingId is not null and > 0)
								{
										return Conflict(new { Error = "El nombre de usuario ya existe" });
								}

								var hashedUser = new GetUsuario(data.Nombre, Encoder.HashPassword(data.Pass));
								var result = await _usuarioRepository.CreateAsync(hashedUser);

								if (!result.Item1)
								{
										return StatusCode(500, new { Error = "No se pudo crear el usuario" });
								}

								return CreatedAtAction(nameof(GetById), new { id = result.Item2 }, new SendUsuario(result.Item2!.Value, hashedUser.Nombre));
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpPut("{id}")] // PUT Usuario/{id}
				public async Task<IActionResult> Update(long id, [FromBody] GetUsuario data)
				{
						try
						{
								if (id <= 0 || data is null || string.IsNullOrWhiteSpace(data.Nombre) || string.IsNullOrWhiteSpace(data.Pass))
								{
										return BadRequest(new { Error = "Datos invalidos para actualizar" });
								}

								var hashedUser = new GetUsuario(data.Nombre, Encoder.HashPassword(data.Pass));

								if (!await _usuarioRepository.UpdateAsync(id, hashedUser))
								{
										return NotFound(new { Error = "Usuario no encontrado" });
								}

								return Ok(new { Message = "Usuario actualizado correctamente" });
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpDelete("{id}")] // DELETE Usuario/{id}
				public async Task<IActionResult> Delete(long id)
				{
						try
						{
								if (id <= 0) return BadRequest(new { Error = "ID invalido" });

								if (!await _usuarioRepository.DeleteAsync(id))
								{
										return NotFound(new { Error = "Usuario no encontrado" });
								}

								return NoContent();
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}
		}
}