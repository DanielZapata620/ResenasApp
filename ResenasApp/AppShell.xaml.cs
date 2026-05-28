namespace ResenasApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("registro", typeof(Views.RegistroPage));
            Routing.RegisterRoute("dashboard", typeof(Views.DashboardPage));
            Routing.RegisterRoute("agregarresena", typeof(Views.AgregarResenaPage));
            Routing.RegisterRoute("editarresena", typeof(Views.EditarResenaPage));
        }
    }
}
