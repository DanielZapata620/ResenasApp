using Microsoft.Extensions.DependencyInjection;
using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class DashboardPage : ContentPage
    {
        private readonly ResenasViewModel viewModel;

        public DashboardPage()
        {
            InitializeComponent();
            viewModel = App.Services.GetRequiredService<ResenasViewModel>();
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.Cargar();
        }
    }
}
