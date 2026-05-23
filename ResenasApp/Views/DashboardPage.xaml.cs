using ResenasApp.ViewModels;

namespace ResenasApp.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage(ResenasViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}