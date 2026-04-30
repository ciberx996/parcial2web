using Microsoft.EntityFrameworkCore;
using ParcialLibreria.Models;

namespace ParcialLibreria.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Libreria> Librerias { get; set; }
		public DbSet<Libro> Libros { get; set; }
	}
}