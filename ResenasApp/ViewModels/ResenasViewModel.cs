using CommunityToolkit.Maui.Alerts;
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

        [ObservableProperty]
        private bool editando;

        [ObservableProperty]
        private bool verMisResenas = false;




        [ObservableProperty]
        private string? mensaje;

        [ObservableProperty]
        private CrearResenaDTO crearResena;

        [ObservableProperty]
        private EditarResenaDTO editarResena;


        [ObservableProperty]
        private bool cargando;



        public ObservableCollection<ResenaDTO> Resenas { get; set; } = new();

        public ResenasViewModel(ResenasApiService resenasService, AuthApiService authService)
        {
            this.resenasService = resenasService;
            this.authService = authService;

        }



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
        public async Task CargarMisResenas()
        {
            VerMisResenas = true;
            Cargando = true;

            Mensaje = "";
            Resenas.Clear();

            var lista = await resenasService.ObtenerMisResenas();
            foreach (var resena in lista)
                Resenas.Add(resena);

            Cargando = false;
        }

        [RelayCommand]
        private async Task Nueva()
        {

            editando = false;
            CrearResena = new();
            await AppShell.Current.GoToAsync("resenaform");
        }

       




        [RelayCommand]
        private async Task Editar(ResenaDTO? resena)
        {
            if (resena == null)
                return;

            editando = true;
            EditarResena = new();
            EditarResena.Id = resena.Id;
            EditarResena.NombrePlatillo = resena.NombrePlatillo;
            EditarResena.Calificacion = resena.Calificacion;
            EditarResena.UbicacionEstablecimiento = resena.UbicacionEstablecimiento;
            EditarResena.Telefono = resena.Telefono = resena.Telefono;
            EditarResena.ImagenUrl = resena.ImagenUrl;



            await AppShell.Current.GoToAsync("editarresena");
        }

        [RelayCommand]
        private async Task CrearNuevaResena()
        {
            Mensaje = "";

            if (string.IsNullOrWhiteSpace(CrearResena.ImagenBase64))
            {
                Mensaje = "Toma una foto del platillo.";
                return;
            }


            await resenasService.CrearResena(CrearResena);
            await Cargar();
            await AppShell.Current.GoToAsync("..");
            await Snackbar.Make(
                   "Se ha creado la reseña",
                   duration: TimeSpan.FromSeconds(3))
                   .Show();
        }

        [RelayCommand]
        private async Task Guardar()
        {
            Mensaje = "";
            await resenasService.EditarResena(EditarResena);
            await Cargar();
            await AppShell.Current.GoToAsync("..");
            await Snackbar.Make(
                  "Se ha guardado la reseña",
                  duration: TimeSpan.FromSeconds(3))
                  .Show();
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

            if (editando)
                EditarResena.ImagenBase64 = Convert.ToBase64String(memoryStream.ToArray());
            else
                CrearResena.ImagenBase64 = Convert.ToBase64String(memoryStream.ToArray());

            if (editando)
                EditarResena.ImagenUrl = foto.FullPath;
            else
                CrearResena.ImagenUrl = foto.FullPath;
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


    }
}
