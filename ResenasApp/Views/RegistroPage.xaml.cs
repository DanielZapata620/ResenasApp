using Microsoft.Extensions.DependencyInjection;
using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class RegistroPage : ContentPage
    {
        public RegistroPage()
        {
            InitializeComponent();
            BindingContext = App.Services.GetRequiredService<AuthViewModel>();
        }
    }
}
