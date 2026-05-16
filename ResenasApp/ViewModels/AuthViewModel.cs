using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ResenasApp.Models;
using ResenasApp.Services;

namespace ResenasApp.ViewModels
{
    public partial class AuthViewModel : ObservableObject
    {
        private readonly AuthApiService authService;

        [ObservableProperty]
        private string? usuario;

        [ObservableProperty]
        private string? contrasena;

        [ObservableProperty]
        private string? nombre;

        [ObservableProperty]
        private string? apellido;

        [ObservableProperty]
        private string? nombreUsuario;

        [ObservableProperty]
        private string? mensaje;

        [ObservableProperty]
        private bool cargando;

        public AuthViewModel(AuthApiService authService)
        {
            this.authService = authService;
        }

        [RelayCommand]
        private async Task Login()
        {
            Cargando = true;
            Mensaje = "";

            var result = await authService.Login(new LoginDTO
            {
                Usuario = Usuario,
                Contrasena = Contrasena
            });

            Cargando = false;

            if (result == null)
            {
                Mensaje = "Usuario o contrasena incorrectos.";
                return;
            }

            Usuario = "";
            Contrasena = "";
            await AppShell.Current.GoToAsync("//dashboard");
        }

        [RelayCommand]
        private async Task Registrar()
        {
            Cargando = true;
            Mensaje = "";

            var result = await authService.Registrar(new RegistroUsuarioDTO
            {
                Nombre = Nombre,
                Apellido = Apellido,
                NombreUsuario = NombreUsuario,
                Contrasena = Contrasena
            });

            Cargando = false;

            if (result == null)
            {
                Mensaje = "No se pudo registrar el usuario.";
                return;
            }

            Nombre = "";
            Apellido = "";
            NombreUsuario = "";
            Contrasena = "";
            await AppShell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task IrRegistro()
        {
            await AppShell.Current.GoToAsync("registro");
        }

        [RelayCommand]
        private async Task IrLogin()
        {
            await AppShell.Current.GoToAsync("..");
        }
    }
}
