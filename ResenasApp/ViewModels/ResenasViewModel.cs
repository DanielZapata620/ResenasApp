using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ResenasApp.Models;
using ResenasApp.Services;
using System.Collections.ObjectModel;

namespace ResenasApp.ViewModels
{
    public partial class ResenasViewModel : ObservableObject
    {
        private readonly ResenasApiService resenasService;
        private readonly AuthApiService authService;
        private string? imagenBase64;
        private int resenaId;
        private bool editando;

        [ObservableProperty]
        private string? nombrePlatillo;

        [ObservableProperty]
        private int calificacion = 5;

        [ObservableProperty]
        private string? ubicacionEstablecimiento;

        [ObservableProperty]
        private string? telefono;

        [ObservableProperty]
        private string? imagenPreview;

        [ObservableProperty]
        private string? mensaje;

        [ObservableProperty]
        private string tituloFormulario = "Nueva resena";

        [ObservableProperty]
        private bool cargando;

        public ResenasViewModel(ResenasApiService resenasService, AuthApiService authService)
        {
            this.resenasService = resenasService;
            this.authService = authService;
            Resenas = new ObservableCollection<ResenaDTO>();
        }

        public ObservableCollection<ResenaDTO> Resenas { get; }

        [RelayCommand]
        public async Task Cargar()
        {
            Cargando = true;
            Mensaje = "";
            Resenas.Clear();

            var lista = await resenasService.ObtenerResenas();
            foreach (var resena in lista)
                Resenas.Add(resena);

            Cargando = false;
        }

        [RelayCommand]
        private async Task Nueva()
        {
            LimpiarFormulario();
            editando = false;
            TituloFormulario = "Nueva resena";
            await AppShell.Current.GoToAsync("resenaform");
        }

        [RelayCommand]
        private async Task Editar(ResenaDTO? resena)
        {
            if (resena == null)
                return;

            editando = true;
            resenaId = resena.Id;
            TituloFormulario = "Editar resena";
            NombrePlatillo = resena.NombrePlatillo;
            Calificacion = resena.Calificacion;
            UbicacionEstablecimiento = resena.UbicacionEstablecimiento;
            Telefono = resena.Telefono;
            ImagenPreview = resena.ImagenUrl;
            imagenBase64 = null;

            await AppShell.Current.GoToAsync("resenaform");
        }

        [RelayCommand]
        private async Task Guardar()
        {
            Mensaje = "";

            if (!editando && string.IsNullOrWhiteSpace(imagenBase64))
            {
                Mensaje = "Toma una foto del platillo.";
                return;
            }

            var result = editando
                ? await resenasService.EditarResena(resenaId, new EditarResenaDTO
                {
                    NombrePlatillo = NombrePlatillo,
                    Calificacion = Calificacion,
                    UbicacionEstablecimiento = UbicacionEstablecimiento,
                    Telefono = Telefono,
                    ImagenBase64 = imagenBase64
                })
                : await resenasService.CrearResena(new CrearResenaDTO
                {
                    NombrePlatillo = NombrePlatillo,
                    Calificacion = Calificacion,
                    UbicacionEstablecimiento = UbicacionEstablecimiento,
                    Telefono = Telefono,
                    ImagenBase64 = imagenBase64
                });

            if (!result)
            {
                Mensaje = "No se pudo guardar la resena.";
                return;
            }

            await Cargar();
            await AppShell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task TomarFoto()
        {
            var foto = await MediaPicker.Default.CapturePhotoAsync();

            if (foto == null)
                return;

            using var stream = await foto.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            imagenBase64 = Convert.ToBase64String(memoryStream.ToArray());
            ImagenPreview = foto.FullPath;
        }

        [RelayCommand]
        private async Task Like(ResenaDTO? resena)
        {
            if (resena != null && await resenasService.Like(resena.Id))
                await Cargar();
        }

        [RelayCommand]
        private async Task Dislike(ResenaDTO? resena)
        {
            if (resena != null && await resenasService.Dislike(resena.Id))
                await Cargar();
        }

        [RelayCommand]
        private async Task Eliminar(ResenaDTO? resena)
        {
            if (resena == null)
                return;

            var confirmar = await Shell.Current.DisplayAlertAsync("Eliminar", "Deseas eliminar esta resena?", "Si", "No");
            if (confirmar && await resenasService.EliminarResena(resena.Id))
                await Cargar();
        }

        [RelayCommand]
        private async Task CerrarSesion()
        {
            authService.CerrarSesion();
            await AppShell.Current.GoToAsync("//login");
        }

        private void LimpiarFormulario()
        {
            resenaId = 0;
            NombrePlatillo = "";
            Calificacion = 5;
            UbicacionEstablecimiento = "";
            Telefono = "";
            imagenBase64 = null;
            ImagenPreview = null;
            Mensaje = "";
        }
    }
}
