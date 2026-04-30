namespace ParcialLibreria.Models
{
	public class Libro
	{
		public int Id { get; set; }
		public int IdLibreria { get; set; }
		public string Tipo { get; set; }  // "fisico" o "digital"
		public string Genero { get; set; }
		public string Nombre { get; set; }
	}
}