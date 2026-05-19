using Microsoft.Extensions.DependencyInjection;
using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class EditarResenaPage : ContentPage
    {
        public EditarResenaPage()
        {
            InitializeComponent();
            BindingContext = App.Services.GetRequiredService<ResenasViewModel>();
        }
    }
}
