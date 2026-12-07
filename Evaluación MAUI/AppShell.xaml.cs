using Evaluación_MAUI.Views;

namespace Evaluación_MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ProductosPage), typeof(ProductosPage));
            Routing.RegisterRoute(nameof(ProductoFormPage), typeof(ProductoFormPage));
            Routing.RegisterRoute(nameof(ProductoDetailPage), typeof(ProductoDetailPage));
        }
    }
}
