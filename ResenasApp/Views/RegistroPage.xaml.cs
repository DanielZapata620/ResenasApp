using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class RegistroPage : ContentPage
    {
        public RegistroPage(AuthViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}