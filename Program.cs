using Prueba.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.ConfigureKestrel(options =>
{
	if (isDocker)
	{
		options.ListenAnyIP(80); 
	}
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
	var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

	try
	{
		// Verifica si puede conectar a la base de datos
		if (context.Database.CanConnect())
		{
			logger.LogInformation(" Conexión a la base de datos exitosa!");
		}
		else
		{
			logger.LogWarning(" No se pudo conectar a la base de datos.");
		}

		// Esto crea la base de datos y todas las tablas definidas en DbContext
		context.Database.EnsureCreated();

		// Ejecuta el seed
		DbSeeder.Seed(context);
		logger.LogInformation(" Base de datos inicializada y seed ejecutado.");
	}
	catch (Exception ex)
	{
		logger.LogError(ex, " Error al conectar o inicializar la base de datos");
	}
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
