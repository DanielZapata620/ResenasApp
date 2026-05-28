using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class AgregarResenaPage : ContentPage
    {
        public AgregarResenaPage(ResenasViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}