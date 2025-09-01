using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prueba.Data;
using Prueba.Models;

namespace Prueba.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class MarcasAutosController : Controller
	{
		private readonly AppDbContext _context;

		public MarcasAutosController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<MarcaAuto>>> GetMarcas()
		{
			var marcas = await _context.MarcasAutos.ToListAsync();
			return Ok(marcas);
		}
	}
}
