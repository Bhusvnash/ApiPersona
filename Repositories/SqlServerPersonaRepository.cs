using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ApiPersonas.Models;
using ApiPersonas.services;

namespace ApiPersonas.Repositories
{
		public class SqlServerPersonaRepository : IPersonaRepository
		{
				private readonly SqlServerConnection _sqlServer;

				public SqlServerPersonaRepository(SqlServerConnection sqlServer)
				{
						_sqlServer = sqlServer;
				}

				/// <summary>
				/// Obtiene todas las personas de la base de datos
				/// </summary>
				public async Task<List<Persona>> GetAllAsync()
				{
						var personas = new List<Persona>();
						try
						{
								await _sqlServer.ConnectionOpenAsync();
								string query = "SELECT id, nombre, telefono FROM personas";
								using (var cmd = new SqlCommand(query, _sqlServer.conn))
								{
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												var telOrd = reader.GetOrdinal("telefono");
												while (await reader.ReadAsync())
												{
														personas.Add(new Persona(
																reader.GetInt64("id"),
																reader.GetString("nombre"),
																reader.IsDBNull(telOrd) ? null : reader.GetString(telOrd)
														));
												}
										}
								}
						}
						finally
						{
								await _sqlServer.ConnectionCloseAsync();
						}
						return personas;
				}

				/// <summary>
				/// Obtiene una persona por su ID en la base de datos
				/// </summary>
				public async Task<Persona?> GetByIdAsync(long id)
				{
						Persona? persona = null;
						try
						{
								await _sqlServer.ConnectionOpenAsync();
								string query = "SELECT id, nombre, telefono FROM personas WHERE id = @id";
								using (var cmd = new SqlCommand(query, _sqlServer.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												if (await reader.ReadAsync())
												{
														var telOrd = reader.GetOrdinal("telefono");
														persona = new Persona(
																reader.GetInt64("id"),
																reader.GetString("nombre"),
																reader.IsDBNull(telOrd) ? null : reader.GetString(telOrd)
														);
												}
										}
								}
						}
						finally
						{
								await _sqlServer.ConnectionCloseAsync();
						}
						return persona;
				}

				/// <summary>
				/// Inserta una Persona en la db
				/// </summary>
				public async Task<(bool, long)> CreateAsync(Persona persona)
				{
						try
						{
								await _sqlServer.ConnectionOpenAsync();
								var query = "INSERT INTO personas (nombre, telefono) OUTPUT INSERTED.id VALUES (@nombre, @telefono)";
								using (var cmd = new SqlCommand(query, _sqlServer.conn))
								{
										cmd.Parameters.AddWithValue("@nombre", persona.Nombre);
										cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);
										var result = await cmd.ExecuteScalarAsync();
										long idGenerado = result != null ? Convert.ToInt64(result) : 0;
										return (idGenerado > 0, idGenerado);
								}
						}
						finally
						{
								await _sqlServer.ConnectionCloseAsync();
						}
				}

				/// <summary>
				/// Actualiza una persona en la base de datos
				/// </summary>
				public async Task<bool> UpdateAsync(Persona persona)
				{
						try
						{
								await _sqlServer.ConnectionOpenAsync();
								string query = "UPDATE personas SET nombre = @nombre, telefono = @telefono WHERE id = @id";
								using (var cmd = new SqlCommand(query, _sqlServer.conn))
								{
										cmd.Parameters.AddWithValue("@id", persona.Id);
										cmd.Parameters.AddWithValue("@nombre", persona.Nombre);
										cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);
										int rowsAffected = await cmd.ExecuteNonQueryAsync();
										return rowsAffected > 0;
								}
						}
						finally
						{
								await _sqlServer.ConnectionCloseAsync();
						}
				}

				/// <summary>
				/// Elimina una persona por ID
				/// </summary>
				public async Task<bool> DeleteByIdAsync(long id)
				{
						try
						{
								await _sqlServer.ConnectionOpenAsync();
								var query = "DELETE FROM personas WHERE id = @id";
								using (var cmd = new SqlCommand(query, _sqlServer.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										int rowsAffected = await cmd.ExecuteNonQueryAsync();
										return rowsAffected > 0;
								}
						}
						finally
						{
								await _sqlServer.ConnectionCloseAsync();
						}
				}
		}
}