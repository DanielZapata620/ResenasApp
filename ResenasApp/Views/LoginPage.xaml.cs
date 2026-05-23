using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(AuthViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}