using System;
using ApiPersonas.Models;
using ApiPersonas.services;
using MySql.Data.MySqlClient;

namespace ApiPersonas.Repositories
{
		public class MysqlUsuarioRepository : IUsuarioRepository
		{
				private readonly MysqlConnection _mysql;

				public MysqlUsuarioRepository(MysqlConnection mysql)
				{
						_mysql = mysql;
				}

				public async Task<List<SendUsuario>> GetAllAsync()
				{
						var usuarios = new List<SendUsuario>();
						try
						{
								await _mysql.OpenAsync();
								string query = "SELECT id, nombre FROM usuario";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												while (await reader.ReadAsync())
												{
														usuarios.Add(
																new SendUsuario
																(
																		reader.GetInt64(reader.GetOrdinal("id")),
																		reader.GetString(reader.GetOrdinal("nombre"))
																)
														);
												}
										}
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
						return usuarios;
				}

				public async Task<SendUsuario?> GetByIdAsync(long id)
				{
						SendUsuario? user = null;
						try
						{
								await _mysql.OpenAsync();
								var query = "SELECT id, nombre FROM usuario WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										using (var reader = await cmd.ExecuteReaderAsync())
										{
												if (await reader.ReadAsync())
												{
														user = new SendUsuario(
																reader.GetInt64(reader.GetOrdinal("id")),
																reader.GetString(reader.GetOrdinal("nombre"))
														);
												}
										}
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
						return user;
				}

				public async Task<(bool, long?)> CreateAsync(GetUsuario user)
				{
						try
						{
								await _mysql.OpenAsync();
								string query = "INSERT INTO usuario (nombre, pass) VALUES (@nombre, @pass)";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@nombre", user.Nombre);
										cmd.Parameters.AddWithValue("@pass", user.Pass);
										int rowsAffected = await cmd.ExecuteNonQueryAsync();
										return (rowsAffected > 0, cmd.LastInsertedId);
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}

				public async Task<bool> UpdateAsync(long id, GetUsuario usuario)
				{
						try
						{
								await _mysql.OpenAsync();
								var query = "UPDATE usuario SET nombre = @nombre, pass = @pass WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
										cmd.Parameters.AddWithValue("@pass", usuario.Pass);
										return await cmd.ExecuteNonQueryAsync() > 0;
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}

				public async Task<bool> DeleteAsync(long id)
				{
						try
						{
								await _mysql.OpenAsync();
								var query = "DELETE FROM usuario WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										return await cmd.ExecuteNonQueryAsync() > 0;
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}

				public async Task<long?> GetByNombreAsync(string nombre)
				{
						try
						{
								await _mysql.OpenAsync();
								var query = "SELECT id FROM usuario WHERE nombre = @nombre";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@nombre", nombre);
										var result = await cmd.ExecuteScalarAsync();
										return result is null or DBNull ? null : Convert.ToInt64(result);
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}

				public async Task<string?> GetPassAsync(long id)
				{
						try
						{
								await _mysql.OpenAsync();
								var query = "SELECT pass FROM usuario WHERE id = @id";
								using (var cmd = new MySqlCommand(query, _mysql.conn))
								{
										cmd.Parameters.AddWithValue("@id", id);
										var result = await cmd.ExecuteScalarAsync();
										return result is null or DBNull ? null : Convert.ToString(result);
								}
						}
						finally
						{
								await _mysql.CloseAsync();
						}
				}
		}
}