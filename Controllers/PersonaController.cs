using Microsoft.AspNetCore.Mvc;
using ApiPersonas.Models;
using ApiPersonas.Repositories;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace ApiPersonas.Controllers
{
		[Authorize]
		[ApiController]
		[Route("[controller]")]
		public class PersonaController : ControllerBase
		{
				private readonly IPersonaRepository _repository;

				public PersonaController(IPersonaRepository repository)
				{
						_repository = repository;
				}

				[AllowAnonymous]
				[HttpGet("/index")] // GET /index
				public IActionResult Index()
				{
						var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "app", "index.html");
						if (!System.IO.File.Exists(ruta))
						{
								return NotFound();
						}
						return PhysicalFile(ruta, "text/html");
				}

				[HttpGet] // GET /persona 
				public async Task<IActionResult> GetAll()
				{
						try
						{
								var personas = await _repository.GetAllAsync();
								return Ok(personas);
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpGet("{id}")] // GET /persona/{id}
				public async Task<IActionResult> GetById(long id)
				{
						try
						{
								if (id <= 0) return BadRequest(new { Error = "ID invalido" });
								var persona = await _repository.GetByIdAsync(id);
								if (persona is null)
								{
										return NotFound(new { Error = "Persona no encontrada" });
								}
								return Ok(persona);
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpPost] // POST /persona
				public async Task<IActionResult> Create([FromBody] Persona persona)
				{
						try
						{
								if (persona is null || string.IsNullOrWhiteSpace(persona.Nombre))
								{
										return BadRequest(new { Error = "El nombre es obligatorio" });
								}
								var (success, id) = await _repository.CreateAsync(persona);
								if (!success)
								{
										return BadRequest(new { Error = "No se pudo crear la persona" });
								}
								persona.Id = id;
								return CreatedAtAction(nameof(GetById), new { id = id }, persona);
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpPut("{id}")] // PUT /persona/{id}
				public async Task<IActionResult> Update(long id, [FromBody] Persona persona)
				{
						try
						{
								if (id <= 0 || persona is null || id != persona.Id || string.IsNullOrWhiteSpace(persona.Nombre))
								{
										return BadRequest(new { Error = "Datos invalidos para actualizar" });
								}
								var result = await _repository.UpdateAsync(persona);
								if (!result)
								{
										return NotFound(new { Error = "Persona no encontrada" });
								}
								return NoContent();
						}
						catch (Exception)
						{
								return StatusCode(500, new { Error = "Internal server error" });
						}
				}

				[HttpDelete("{id}")] // DELETE /persona/{id}
				public async Task<IActionResult> Delete(long id)
				{
						try
						{
								if (id <= 0) return BadRequest(new { Error = "ID invalido" });
								var result = await _repository.DeleteByIdAsync(id);
								if (!result)
								{
										return NotFound(new { Error = "Persona no encontrada" });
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