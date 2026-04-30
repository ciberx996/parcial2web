using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParcialLibreria.Data;
using ParcialLibreria.Models;

namespace ParcialLibreria.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class LibrosController : ControllerBase
	{
		private readonly AppDbContext _context;

		public LibrosController(AppDbContext context)
		{
			_context = context;
		}

		// ✅ PUNTO 2 - GET todos los libros
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Libro>>> GetLibros()
		{
			return await _context.Libros.ToListAsync();
		}

		// ✅ PUNTO 2 - GET libro por ID
		[HttpGet("{id}")]
		public async Task<ActionResult<Libro>> GetLibro(int id)
		{
			var libro = await _context.Libros.FindAsync(id);
			if (libro == null) return NotFound();
			return libro;
		}

		// ✅ PUNTO 2 - POST crear libro
		[HttpPost]
		public async Task<ActionResult<Libro>> PostLibro(Libro libro)
		{
			_context.Libros.Add(libro);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetLibro), new { id = libro.Id }, libro);
		}

		// ✅ PUNTO 2 - PUT actualizar libro
		[HttpPut("{id}")]
		public async Task<IActionResult> PutLibro(int id, Libro libro)
		{
			if (id != libro.Id) return BadRequest();
			_context.Entry(libro).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ✅ PUNTO 2 - DELETE eliminar libro
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteLibro(int id)
		{
			var libro = await _context.Libros.FindAsync(id);
			if (libro == null) return NotFound();
			_context.Libros.Remove(libro);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// ✅ PUNTO 3 - Ordenar libros por nombre
		[HttpGet("ordenados")]
		public async Task<ActionResult<IEnumerable<Libro>>> GetLibrosOrdenados()
		{
			return await _context.Libros.OrderBy(l => l.Nombre).ToListAsync();
		}

		// ✅ PUNTO 4 - Mostrar solo libros físicos
		[HttpGet("fisicos")]
		public async Task<ActionResult<IEnumerable<Libro>>> GetLibrosFisicos()
		{
			return await _context.Libros
				.Where(l => l.Tipo.ToLower() == "fisico")
				.ToListAsync();
		}

		// ✅ PUNTO 5 - Buscar libros por género
		[HttpGet("genero/{genero}")]
		public async Task<ActionResult<IEnumerable<Libro>>> GetLibrosPorGenero(string genero)
		{
			return await _context.Libros
				.Where(l => l.Genero.ToLower() == genero.ToLower())
				.ToListAsync();
		}

		// ✅ PUNTO 6 - Solo mostrar el nombre del libro
		[HttpGet("nombres")]
		public async Task<ActionResult<IEnumerable<string>>> GetNombresLibros()
		{
			return await _context.Libros
				.Select(l => l.Nombre)
				.ToListAsync();
		}
	}
}