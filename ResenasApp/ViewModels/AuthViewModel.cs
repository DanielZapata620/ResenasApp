using CommunityToolkit.Maui.Alerts;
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
        private LoginDTO loginDTO = new LoginDTO();

        [ObservableProperty]
        private RegistroUsuarioDTO registroUsuarioDTO = new RegistroUsuarioDTO();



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
            try
            {
                Cargando = true;
                Mensaje = "";

                var result = await authService.Login(LoginDTO);

                Cargando = false;

                if (result == null)
                {
                    Mensaje = "Usuario o contrasena incorrectos.";

                }
                else
                {
                    LoginDTO = new();
                    await AppShell.Current.GoToAsync("//dashboard");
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
            await AppShell.Current.GoToAsync("registro");
        }

        [RelayCommand]
        private async Task IrLogin()
        {
            await AppShell.Current.GoToAsync("..");
        }
    }
}
