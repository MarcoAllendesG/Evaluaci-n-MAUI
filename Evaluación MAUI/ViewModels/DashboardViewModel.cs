using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Evaluación_MAUI.Models;
using Evaluación_MAUI.Services;
using System.Collections.ObjectModel;

namespace Evaluación_MAUI.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        [ObservableProperty]
        private int totalProductos;

        [ObservableProperty]
        private int unidadesTotalesStock;

        [ObservableProperty]
        private decimal valorTotalInventario;

        [ObservableProperty]
        private decimal precioPromedioProductos;

        [ObservableProperty]
        private int productosStockCritico;

        public ObservableCollection<MovimientoInventario> UltimosMovimientos { get; } = new();

        public DashboardViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            Title = "Panel de Bodega";
        }

        [RelayCommand]
        public async Task LoadDashboardDataAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var productos = await _dbService.GetProductosAsync();
                var movimientos = await _dbService.GetAllMovimientosAsync();

                TotalProductos = productos.Count;
                UnidadesTotalesStock = productos.Sum(p => p.StockActual);
                ValorTotalInventario = productos.Sum(p => p.ValorTotalStock);
                PrecioPromedioProductos = productos.Any() ? productos.Average(p => p.PrecioUnitario) : 0m;
                ProductosStockCritico = productos.Count(p => p.TieneStockCritico);

                UltimosMovimientos.Clear();
                foreach (var mov in movimientos.Take(5))
                {
                    UltimosMovimientos.Add(mov);
                }
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error de Carga", $"No se pudieron calcular las métricas: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToCatalogoAsync()
        {
            await Shell.Current.GoToAsync("ProductosPage");
        }

        [RelayCommand]
        private async Task GoToNuevoProductoAsync()
        {
            await Shell.Current.GoToAsync("ProductoFormPage");
        }
    }
}
