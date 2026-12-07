using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Evaluación_MAUI.Models;
using Evaluación_MAUI.Services;
using System.Collections.ObjectModel;

namespace Evaluación_MAUI.ViewModels
{
    public partial class ProductosViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private List<Producto> _todosLosProductos = new();

        public ObservableCollection<Producto> ProductosFiltrados { get; } = new();

        [ObservableProperty]
        private string textoBusqueda = string.Empty;

        [ObservableProperty]
        private bool soloStockCritico;

        [ObservableProperty]
        private Producto? productoSeleccionado;

        public ProductosViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            Title = "Catálogo de Productos";
        }

        partial void OnTextoBusquedaChanged(string value) => AplicarFiltros();

        partial void OnSoloStockCriticoChanged(bool value) => AplicarFiltros();

        partial void OnProductoSeleccionadoChanged(Producto? value)
        {
            if (value is not null)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    var id = value.IdProducto;
                    ProductoSeleccionado = null;
                    await Shell.Current.GoToAsync($"ProductoDetailPage?IdProducto={id}");
                });
            }
        }

        [RelayCommand]
        public async Task LoadProductosAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                _todosLosProductos = await _dbService.GetProductosAsync();
                AplicarFiltros();
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", $"Error al cargar el catálogo: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void AplicarFiltros()
        {
            var query = _todosLosProductos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                var filtro = TextoBusqueda.Trim().ToLower();
                query = query.Where(p =>
                    p.Nombre.ToLower().Contains(filtro) ||
                    p.CodigoSKU.ToLower().Contains(filtro) ||
                    p.NombreCategoria.ToLower().Contains(filtro));
            }

            if (SoloStockCritico)
            {
                query = query.Where(p => p.TieneStockCritico);
            }

            ProductosFiltrados.Clear();
            foreach (var prod in query)
            {
                ProductosFiltrados.Add(prod);
            }
        }

        [RelayCommand]
        private async Task GoToAgregarProductoAsync()
        {
            await Shell.Current.GoToAsync("ProductoFormPage");
        }
    }
}