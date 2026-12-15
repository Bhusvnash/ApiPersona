using System.Text;
using ApiPersonas.Repositories;
using ApiPersonas.services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers();

/// DI
builder.Services.AddScoped<MysqlConnection>();
builder.Services.AddScoped<SqlServerConnection>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPersonaRepository, MysqlPersonaRepository>();
builder.Services.AddScoped<IUsuarioRepository, MysqlUsuarioRepository>();

var jwtKey = builder.Configuration["Jwt:Key"]
		?? throw new InvalidOperationException("Jwt:Key not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
		.AddJwtBearer(options =>
		{
				options.TokenValidationParameters = new TokenValidationParameters
				{
						ValidateIssuer = true,
						ValidateAudience = true,
						ValidateLifetime = true,
						ValidateIssuerSigningKey = true,
						ValidIssuer = builder.Configuration["Jwt:Issuer"],
						ValidAudience = builder.Configuration["Jwt:Audience"],
						IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
				};
		});

builder.Services.AddCors(options =>
{
		options.AddPolicy("dev", policity =>
		{
				policity.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
		});
});

// Configure the HTTP request pipeline.
Console.ForegroundColor = ConsoleColor.White;
var app = builder.Build();
app.UseCors("dev");//any origins to fecht

app.Use(async (context, next) =>
{
		var inicio = DateTime.Now;
		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.WriteLine("\n======================================================");
		Console.WriteLine($"#  {context.Request.Method,-6} {context.Request.Path,-27} ");
		Console.WriteLine($"#  {inicio:HH:mm:ss.fff}");
		Console.ResetColor();
		await next();
		var duracion = DateTime.Now - inicio;
		Console.ForegroundColor = context.Response.StatusCode switch
		{
				>= 200 and < 300 => ConsoleColor.Green,
				>= 300 and < 400 => ConsoleColor.Yellow,
				>= 400 => ConsoleColor.Red,
				_ => ConsoleColor.White
		};

		Console.WriteLine(
				$" └[{context.Response.StatusCode}]:: " + $"{context.Request.Method}  {context.Request.Path}	:: " + $"({duracion.TotalMilliseconds:0.0} ms)"
		);
		Console.ResetColor();
});

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Use(async (context, next) =>
{
		if (context.Request.Path == "/")
		{
				context.Response.Redirect("/auth/login.html");
				return;
		}
		await next();
});
app.Run();