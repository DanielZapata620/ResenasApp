using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using ResenasApp.Models;
using ResenasApp.Services;


namespace ResenasApp.ViewModels
{
    public partial class AuthViewModel : ObservableObject
    {
        private readonly AuthService authService;
        private readonly ResenasViewModel resenasViewModel;
        [ObservableProperty]
        private LoginDTO loginDTO = new LoginDTO();

        [ObservableProperty]
        private RegistroUsuarioDTO registroUsuarioDTO = new RegistroUsuarioDTO();



        [ObservableProperty]
        private string? mensaje;

        [ObservableProperty]
        private bool cargando;

        public AuthViewModel(AuthService authService,ResenasViewModel resenasViewModel)
        {
            this.authService = authService;
            this.resenasViewModel = resenasViewModel;
        }

        [RelayCommand]
        private async Task Login()
        {
            try
            {
                Cargando = true;
                Mensaje = "";

                if(string.IsNullOrEmpty(LoginDTO.Usuario) || string.IsNullOrEmpty(LoginDTO.Contrasena))
                {
                    Cargando = false;
                    Mensaje = "Por favor ingrese su usuario y contrasena.";
                    return;
                }

                var result = await authService.Login(LoginDTO);

                Cargando = false;

                if (result == null)
                {
                    Mensaje = "Usuario o contrasena incorrectos.";

                }
                else
                {
                    Mensaje = "";

                    await resenasViewModel.Cargar();
                    await AppShell.Current.GoToAsync("//dashboard");

                    Cargando = false;
                    LoginDTO = new();


                }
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
        private async Task Registrar()
        {
            try
            {

                Cargando = true;
                Mensaje = "";

                if (string.IsNullOrEmpty(RegistroUsuarioDTO.Nombre) || string.IsNullOrEmpty(RegistroUsuarioDTO.Contrasena) || string.IsNullOrEmpty(RegistroUsuarioDTO.Apellido) || string.IsNullOrEmpty(RegistroUsuarioDTO.NombreUsuario))
                {
                    Cargando = false;
                    Mensaje = "Llene todos los datos para poder continuar";
                    return;
                }

                var result = await authService.Registrar(RegistroUsuarioDTO);

                Cargando = false;

                if (result == null)
                {
                    RegistroUsuarioDTO = new();
                    await AppShell.Current.GoToAsync("..");

                }
                else
                {
                    Mensaje = result;

                }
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
        private async Task IrRegistro()
        {
            RegistroUsuarioDTO = new();
            Mensaje = "";
            Cargando = false;
            await AppShell.Current.GoToAsync("registro");
        }

        [RelayCommand]
        private async Task IrLogin()
        {
            LoginDTO = new();
            Mensaje = "";
            Cargando = false;
            await AppShell.Current.GoToAsync("..");
        }
    }
}
