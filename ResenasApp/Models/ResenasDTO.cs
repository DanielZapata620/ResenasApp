using CommunityToolkit.Mvvm.ComponentModel;

namespace ResenasApp.Models
{
    public partial class CrearResenaDTO : ObservableObject
    {
        public string? NombrePlatillo { get; set; }
        [ObservableProperty]
        private int calificacion;
        public string? UbicacionEstablecimiento { get; set; }
        public string? Telefono { get; set; }
        public string? ImagenBase64 { get; set; }
        [ObservableProperty]
        private string? imagenUrl;
    }

    public partial class EditarResenaDTO : ObservableObject
    {
        public int Id { get; set; }
        public string? NombrePlatillo { get; set; }

        [ObservableProperty]
        private int calificacion;

        public string? UbicacionEstablecimiento { get; set; }
        public string? Telefono { get; set; }
        public string? ImagenBase64 { get; set; }

        [ObservableProperty]
        private string? imagenUrl;
    }

    public partial class ResenaDTO : ObservableObject
    {
        public int Id { get; set; }
        public string NombrePlatillo { get; set; } = null!;
        public int Calificacion { get; set; }
        public string UbicacionEstablecimiento { get; set; } = null!;
        public string? Telefono { get; set; }
        public string Imagen { get; set; } = null!;
        public string ImagenUrl { get; set; } = null!;

        [ObservableProperty]
        private int likes;

        [ObservableProperty]
        private int dislikes;

        [ObservableProperty]
        private int miReaccion;

        public DateTime FechaCreacion { get; set; }
        public UsuarioDTO Usuario { get; set; } = null!;
    }
}
