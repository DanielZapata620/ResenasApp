using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class ResenaFormPage : ContentPage
    {
        public ResenaFormPage(ResenasViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}