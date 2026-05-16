using Microsoft.Extensions.DependencyInjection;
using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            BindingContext = App.Services.GetRequiredService<AuthViewModel>();
        }
    }
}
