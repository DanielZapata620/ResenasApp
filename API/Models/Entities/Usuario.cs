namespace API.Models.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string NombreUsuario { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
        public ICollection<Resena> Resenas { get; set; } = new List<Resena>();
        public ICollection<Reaccionresena> Reaccionresenas { get; set; } = new List<Reaccionresena>();
    }
}
