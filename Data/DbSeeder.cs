using Prueba.Models;

namespace Prueba.Data
{
	public static class DbSeeder
	{
		public static void Seed(AppDbContext context)
		{
			if (!context.MarcasAutos.Any())
			{
				context.MarcasAutos.AddRange(
					new MarcaAuto { Id = 1, Nombre = "Toyota" },
					new MarcaAuto { Id = 2, Nombre = "Ford" },
					new MarcaAuto { Id = 3, Nombre = "Chevrolet" }
				);
				context.SaveChanges();
			}
		}
	}
}
