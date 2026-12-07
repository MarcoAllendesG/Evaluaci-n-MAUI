using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Evaluación_MAUI.Models;
using Evaluación_MAUI.Services;
using System.Collections.ObjectModel;

namespace Evaluación_MAUI.ViewModels
{
    [QueryProperty(nameof(IdProducto), "IdProducto")]
    public partial class ProductoFormViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        [ObservableProperty]
        private int idProducto;

        [ObservableProperty]
        private string codigoSKU = string.Empty;

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string notas = string.Empty;

        [ObservableProperty]
        private string precioText = string.Empty;

        [ObservableProperty]
        private string stockActualText = string.Empty;

        [ObservableProperty]
        private string stockMinimoText = string.Empty;

        [ObservableProperty]
        private bool estaActivo = true;

        [ObservableProperty]
        private Categoria? categoriaSeleccionada;

        [ObservableProperty]
        private Proveedor? proveedorSeleccionado;

        public ObservableCollection<Categoria> Categorias { get; } = new();
        public ObservableCollection<Proveedor> Proveedores { get; } = new();

        public ProductoFormViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            Title = "Nuevo Producto";
        }

        [RelayCommand]
        public async Task InitializeAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var cats = await _dbService.GetCategoriasAsync();
                var provs = await _dbService.GetProveedoresAsync();

                Categorias.Clear();
                foreach (var c in cats) Categorias.Add(c);

                Proveedores.Clear();
                foreach (var p in provs) Proveedores.Add(p);

                if (IdProducto > 0)
                {
                    Title = "Editar Producto";
                    var producto = await _dbService.GetProductoByIdAsync(IdProducto);
                    if (producto is not null)
                    {
                        CodigoSKU = producto.CodigoSKU;
                        Nombre = producto.Nombre;
                        Notas = producto.Notas;
                        PrecioText = producto.PrecioUnitario.ToString("0.##");
                        StockActualText = producto.StockActual.ToString();
                        StockMinimoText = producto.StockMinimo.ToString();
                        EstaActivo = producto.EstaActivo;

                        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.IdCategoria == producto.IdCategoria);
                        ProveedorSeleccionado = Proveedores.FirstOrDefault(p => p.IdProveedor == producto.IdProveedor);
                    }
                }
                else
                {
                    Title = "Nuevo Producto";
                    CategoriaSeleccionada = Categorias.FirstOrDefault();
                    ProveedorSeleccionado = Proveedores.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", $"No se pudieron cargar los datos del formulario: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveProductoAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(CodigoSKU) || string.IsNullOrWhiteSpace(Nombre))
            {
                await ShowAlertAsync("Validación", "El Código SKU y el Nombre del producto son obligatorios.");
                return;
            }

            if (CategoriaSeleccionada is null || ProveedorSeleccionado is null)
            {
                await ShowAlertAsync("Validación", "Debes seleccionar una Categoría y un Proveedor válidos.");
                return;
            }

            if (!decimal.TryParse(PrecioText, out decimal precio) || precio <= 0)
            {
                await ShowAlertAsync("Validación", "Ingresa un Precio Unitario numérico mayor a 0.");
                return;
            }

            if (!int.TryParse(StockActualText, out int stockActual) || stockActual < 0)
            {
                await ShowAlertAsync("Validación", "El Stock Actual debe ser un número entero igual o mayor a 0.");
                return;
            }

            if (!int.TryParse(StockMinimoText, out int stockMinimo) || stockMinimo < 0)
            {
                await ShowAlertAsync("Validación", "El Stock Mínimo debe ser un número entero igual o mayor a 0.");
                return;
            }

            try
            {
                IsBusy = true;

                var producto = new Producto
                {
                    IdProducto = IdProducto,
                    CodigoSKU = CodigoSKU.Trim().ToUpper(),
                    Nombre = Nombre.Trim(),
                    Notas = Notas?.Trim() ?? string.Empty,
                    PrecioUnitario = precio,
                    StockActual = stockActual,
                    StockMinimo = stockMinimo,
                    EstaActivo = EstaActivo,
                    IdCategoria = CategoriaSeleccionada.IdCategoria,
                    IdProveedor = ProveedorSeleccionado.IdProveedor
                };

                await _dbService.SaveProductoAsync(producto);
                await ShowAlertAsync("Éxito", "Producto guardado correctamente en bodega.");
                await Shell.Current.GoToAsync("..");
            }
            catch (InvalidOperationException ex)
            {
                await ShowAlertAsync("Registro Duplicado", ex.Message);
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error de Base de Datos", $"No se pudo guardar el registro: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CancelarAsync()
        {
            bool confirmar = await ShowConfirmAsync("Cancelar", "¿Seguro que deseas salir? Los cambios no guardados se perderán.");
            if (confirmar)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}