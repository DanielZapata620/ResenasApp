using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class EditarResenaPage : ContentPage
    {
        public EditarResenaPage(ResenasViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}