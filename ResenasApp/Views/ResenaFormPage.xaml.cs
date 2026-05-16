using Microsoft.Extensions.DependencyInjection;
using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class ResenaFormPage : ContentPage
    {
        public ResenaFormPage()
        {
            InitializeComponent();
            BindingContext = App.Services.GetRequiredService<ResenasViewModel>();
        }
    }
}
