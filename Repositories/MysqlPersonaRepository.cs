using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using ApiPersonas.Models;
using ApiPersonas.services;

namespace ApiPersonas.Repositories
{
		/// <summary>
		/// Repository class para manejar Persona entity en la base de datos
		/// </summary>
		public class MysqlPersonaRepository : IPersonaRepository
		{
				private readonly MysqlConnection _mysql;

				public MysqlPersonaRepository(MysqlConnection mysql)
				{
						_mysql = mysql;
				}

				/// <summary>
				/// Obtiene todas las personas de la base de datos
				/// </summary>
				public async Task<List<Persona>> GetAllAsync()
				{
						var personas = new List<Persona>();
						try
						{
								await _mysql.OpenAsync();
								string query = "SELECT id, nombre, telefono FROM personas";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												var idOrd = reader.GetOrdinal("id");
												var nombreOrd = reader.GetOrdinal("nombre");
												var telOrd = reader.GetOrdinal("telefono");
												while (await reader.ReadAsync())
												{
														personas.Add(new Persona(
																reader.GetInt64(idOrd),
																reader.GetString(nombreOrd),
																reader.IsDBNull(telOrd) ? null : reader.GetString(telOrd)
														));
												}
										}
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
						return personas;
				}

				/// <summary>
				/// Obtiene una persona por su ID de la base de datos
				/// </summary>
				public async Task<Persona?> GetByIdAsync(long id)
				{
						Persona? persona = null;
						try
						{
								await _mysql.OpenAsync();
								string query = "SELECT id, nombre, telefono FROM personas WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												if (await reader.ReadAsync())
												{
														var telOrd = reader.GetOrdinal("telefono");
														persona = new Persona(
																reader.GetInt64(reader.GetOrdinal("id")),
																reader.GetString(reader.GetOrdinal("nombre")),
																reader.IsDBNull(telOrd) ? null : reader.GetString(telOrd)
														);
												}
										}
								}
						}
						finally
						{
								await _mysql.CloseAsync();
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
								await _mysql.OpenAsync();
								string query = "INSERT INTO personas (nombre, telefono) VALUES (@nombre, @telefono)";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@nombre", persona.Nombre);
										cmd.Parameters.AddWithValue("@telefono", (object?)persona.Telefono ?? DBNull.Value);
										int rowsAffected = await cmd.ExecuteNonQueryAsync();
										return (rowsAffected > 0, cmd.LastInsertedId);
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}

				/// <summary>
				/// Actualiza una persona en la base de datos
				/// </summary>
				public async Task<bool> UpdateAsync(Persona persona)
				{
						try
						{
								await _mysql.OpenAsync();
								string query = "UPDATE personas SET nombre = @nombre, telefono = @telefono WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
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
								await _mysql.CloseAsync();
						}
				}

				/// <summary>
				/// Elimina una persona de la base de datos por su ID
				/// </summary>
				public async Task<bool> DeleteByIdAsync(long id)
				{
						try
						{
								await _mysql.OpenAsync();
								string query = "DELETE FROM personas WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);

										int rowsAffected = await cmd.ExecuteNonQueryAsync();
										return rowsAffected > 0;
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}
		}
}

