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
        private readonly ResenasService resenasService;
        private readonly AuthService authService;
        private readonly FotosService fotosService;
        [ObservableProperty]
        private bool editando;

        [ObservableProperty]
        private bool verMisResenas = false;

        [ObservableProperty]
        private string filtro;

        [ObservableProperty]
        private string? mensaje;

        [ObservableProperty]
        private CrearResenaDTO crearResena;

        [ObservableProperty]
        private EditarResenaDTO editarResena; 

        [ObservableProperty]
        private int estrellaSeleccionada = 4;

        [ObservableProperty]
        private bool cargando;

        public ObservableCollection<ResenaDTO> Resenas { get; set; } = new();
        public ObservableCollection<ResenaDTO> ResenasFiltradas { get; set; } = new();

        public ResenasViewModel(ResenasService resenasService, AuthService authService, FotosService fotosService)
        {
            this.resenasService = resenasService;
            this.authService = authService;
            this.fotosService = fotosService;
        }

        partial void OnEstrellaSeleccionadaChanged(int value)
        {

            Filtrar();
        }

        [RelayCommand]
       
        public void Filtrar()
        {
            ResenasFiltradas.Clear();

            var calificacion = EstrellaSeleccionada + 1;
            var filtro = Filtro?.ToLower();

            var filtradas = Resenas.Where(r =>
                r.Calificacion == calificacion &&
                (
                    string.IsNullOrWhiteSpace(filtro) ||
                    r.NombrePlatillo.ToLower().Contains(filtro) ||
                    r.UbicacionEstablecimiento.ToLower().Contains(filtro) ||
                    (!string.IsNullOrWhiteSpace(r.Telefono) && r.Telefono.ToLower().Contains(filtro))
                )).ToList();

            filtradas.ForEach(x => ResenasFiltradas.Add(x));
        }

        [RelayCommand]
        public async Task Cargar()
        {
            try
            {
                VerMisResenas = false;
                Cargando = true;
                Mensaje = "";
                Resenas.Clear();
                ResenasFiltradas.Clear();
                Filtro = "";

                var resultado = await resenasService.ObtenerResenas();

                if (resultado.Error != null)
                {
                    Cargando = false;

                    await Snackbar.Make(
                        resultado.Error,
                        duration: TimeSpan.FromSeconds(3))
                        .Show();

                    return;
                }

                var lista = resultado.Resenas;

                foreach (var resena in lista)
                {
                    Resenas.Add(resena);
                    
                }

                Filtrar();

                Cargando = false;
            }
            catch (Exception ex)
            {
                Cargando = false;

                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        public async Task CargarMisResenas()
        {
            try
            {
                VerMisResenas = true;
                Cargando = true;
                Mensaje = "";
                Filtro = "";
                Resenas.Clear();
                ResenasFiltradas.Clear();

                var resultado = await resenasService.ObtenerMisResenas();

                if (resultado.Error != null)
                {
                    Cargando = false;

                    await Snackbar.Make(
                        resultado.Error,
                        duration: TimeSpan.FromSeconds(3))
                        .Show();

                    return;
                }

                var lista = resultado.Resenas;

                foreach (var resena in lista)
                {
                    Resenas.Add(resena);
                  
                }

                Filtrar();

                Cargando = false;
            }
            catch (Exception ex)
            {
                Cargando = false;
                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task IrAgregar()
        {
            Editando = false;
            Mensaje = "";
            CrearResena = new();
            await AppShell.Current.GoToAsync("agregarresena");
        }

        [RelayCommand]
        private async Task IrEditar(ResenaDTO? resena)
        {
            if (resena == null)
                return;

            Mensaje = "";
            Editando = true;
            EditarResena = new();
            EditarResena.Id = resena.Id;
            EditarResena.NombrePlatillo = resena.NombrePlatillo;
            EditarResena.Calificacion = resena.Calificacion;
            EditarResena.UbicacionEstablecimiento = resena.UbicacionEstablecimiento;
            EditarResena.Telefono = resena.Telefono;
            EditarResena.ImagenUrl = resena.ImagenUrl;

            await AppShell.Current.GoToAsync("editarresena");
        }

        [RelayCommand]
        private async Task CrearNuevaResena()
        {
            try
            {
                Cargando = true;
                Mensaje = "";

                if (string.IsNullOrWhiteSpace(CrearResena.ImagenBase64))
                {
                    Mensaje = "Toma una foto del platillo.";
                    Cargando = false;
                    return;
                }

                if (string.IsNullOrEmpty(CrearResena.NombrePlatillo)||string.IsNullOrEmpty(CrearResena.UbicacionEstablecimiento))
                {
                    Mensaje = "Ingrese el nombre o ubicacion de la reseña";
                    Cargando = false;
                    return;
                }

                var error = await resenasService.CrearResena(CrearResena);

                if (error != null)
                {
                    Mensaje = error;
                    Cargando = false;
                    return;
                }

                Cargando = false;

                await Snackbar.Make(
                    "Se ha creado la reseña",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();

                await RegresarDashboard();
            }
            catch (Exception ex)
            {
                Cargando = false;

                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task Guardar()
        {
            try
            {
                Cargando = true;
                Mensaje = "";

                if (string.IsNullOrEmpty(EditarResena.NombrePlatillo) || string.IsNullOrEmpty(EditarResena.UbicacionEstablecimiento))
                {
                    Mensaje = "Ingrese el nombre o ubicacion de la reseña";
                    Cargando = false;
                    return;
                }

                var error = await resenasService.EditarResena(EditarResena);

                if (error != null)
                {
                    Mensaje = error;
                    Cargando = false;
                    return;
                }

                Cargando = false;

                await Snackbar.Make(
                    "Se ha guardado la reseña",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();

                await RegresarDashboard();
            }
            catch (Exception ex)
            {
                Cargando = false;

                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task TomarFoto()
        {
            Mensaje = "";

            var ruta = await fotosService.TomarFoto();

            if (ruta == null)
            {
                Mensaje = "No se pudo tomar la foto.";
            }
            else
            {
                await MostrarImagen(ruta);
            }
        }

        [RelayCommand]
        public async Task TomarFotoGaleria()
        {
            Mensaje = "";

            var ruta = await fotosService.TomarFotoGaleria();

            if (ruta == null)
            {
                Mensaje = "No se pudo seleccionar la foto.";
            }
            else
            {
                await MostrarImagen(ruta);
            }
        }

        private async Task MostrarImagen(string ruta)
        {
            var bytes = await File.ReadAllBytesAsync(ruta);
            var imagenBase64 = Convert.ToBase64String(bytes);

            if (Editando)
            {
                EditarResena.ImagenBase64 = imagenBase64;
                EditarResena.ImagenUrl = ruta;
            }
            else
            {
                CrearResena.ImagenBase64 = imagenBase64;
                CrearResena.ImagenUrl = ruta;
            }
        }

        [RelayCommand]
        private async Task Eliminar(ResenaDTO? resena)
        {
            try
            {
                if (resena == null)
                    return;

                var confirmarEliminacion = await Shell.Current.DisplayAlertAsync("Eliminar", "Deseas eliminar esta resena?", "Si", "No");

                if (!confirmarEliminacion)
                    return;

                Cargando = true;

                var error = await resenasService.EliminarResena(resena.Id);

                if (error != null)
                {
                    Cargando = false;

                    await Snackbar.Make(
                        error,
                        duration: TimeSpan.FromSeconds(3))
                        .Show();
                    return;
                }

                Cargando = false;

                await Snackbar.Make(
                    "Se ha eliminado la reseña",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();

                await CargarMisResenas();
            }
            catch (Exception ex)
            {
                Cargando = false;

                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task CerrarSesion()
        {
            
            authService.CerrarSesion();
            VerMisResenas = false;
            Mensaje = "";
            Filtro = "";
            Resenas.Clear();
            ResenasFiltradas.Clear();
            await AppShell.Current.GoToAsync("//login");
        }

        [RelayCommand]
        private void IncrementarCalificacion()
        {
            if (Editando)
            {
                if (EditarResena.Calificacion < 5)
                    EditarResena.Calificacion++;
            }
            else
            {
                if (CrearResena.Calificacion < 5)
                    CrearResena.Calificacion++;
            }
        }

        [RelayCommand]
        private void DisminuirCalificacion()
        {
            if (Editando)
            {
                if (EditarResena.Calificacion > 1)
                    EditarResena.Calificacion--;
            }
            else
            {
                if (CrearResena.Calificacion > 1)
                    CrearResena.Calificacion--;
            }
        }

        [RelayCommand]
        private async Task Like(ResenaDTO? resena)
        {
            try
            {
                if (resena == null)
                    return;

                var reaccionAnterior = resena.MiReaccion;

                var error = await resenasService.Like(resena);

                if (error != null)
                {
                    await Snackbar.Make(
                        error,
                        duration: TimeSpan.FromSeconds(3))
                        .Show();
                    return;
                }

                await Snackbar.Make(
                    reaccionAnterior == 1 ? "Se ha eliminado tu reacción" : "Se ha registrado tu reacción",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
            catch (Exception ex)
            {
                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task Dislike(ResenaDTO? resena)
        {
            try
            {
                if (resena == null)
                    return;

                var reaccionAnterior = resena.MiReaccion;

                var error = await resenasService.Dislike(resena);

                if (error != null)
                {
                    await Snackbar.Make(
                        error,
                        duration: TimeSpan.FromSeconds(3))
                        .Show();
                    return;
                }

                await Snackbar.Make(
                    reaccionAnterior == 2 ? "Se ha eliminado tu reacción" : "Se ha registrado tu reacción",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
            catch (Exception ex)
            {
                await Snackbar.Make(
                    ex.Message,
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }

        [RelayCommand]
        private async Task RegresarDashboard()
        {
            Mensaje = "";
            Editando = false;
            

            await CargarMisResenas();
            await AppShell.Current.GoToAsync("//dashboard");
        }

        [RelayCommand]
        private async Task MarcarTelefono(ResenaDTO? resena)
        {
            if (string.IsNullOrWhiteSpace(resena?.Telefono))
                return;

            try
            {
                PhoneDialer.Default.Open(resena.Telefono);
            }
            catch (Exception ex)
            {
                await Snackbar.Make(
                    $"No se pudo abrir el marcador: {ex.Message}",
                    duration: TimeSpan.FromSeconds(3))
                    .Show();
            }
        }
    }
}
