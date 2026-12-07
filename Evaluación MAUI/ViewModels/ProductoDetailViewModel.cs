using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Evaluación_MAUI.Models;
using Evaluación_MAUI.Services;
using System.Collections.ObjectModel;

namespace Evaluación_MAUI.ViewModels
{
    [QueryProperty(nameof(IdProducto), "IdProducto")]
    public partial class ProductoDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        [ObservableProperty]
        private int idProducto;

        [ObservableProperty]
        private Producto? producto;

        [ObservableProperty]
        private string tipoMovimientoSeleccionado = "Entrada";

        [ObservableProperty]
        private string cantidadMovimientoText = string.Empty;

        [ObservableProperty]
        private DateTime fechaMovimiento = DateTime.Now;

        [ObservableProperty]
        private string observacionesMovimiento = string.Empty;

        public List<string> TiposMovimiento { get; } = new() { "Entrada", "Salida" };

        public ObservableCollection<MovimientoInventario> HistorialMovimientos { get; } = new();

        public ProductoDetailViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            Title = "Detalle del Producto";
        }

        [RelayCommand]
        public async Task LoadDetalleAsync()
        {
            if (IsBusy || IdProducto <= 0) return;

            try
            {
                IsBusy = true;

                Producto = await _dbService.GetProductoByIdAsync(IdProducto);
                var movimientos = await _dbService.GetMovimientosPorProductoAsync(IdProducto);

                HistorialMovimientos.Clear();
                foreach (var m in movimientos)
                {
                    HistorialMovimientos.Add(m);
                }
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", $"No se pudo cargar el detalle: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RegistrarMovimientoAsync()
        {
            if (IsBusy || Producto is null) return;

            if (!int.TryParse(CantidadMovimientoText, out int cantidad) || cantidad <= 0)
            {
                await ShowAlertAsync("Validación", "Ingresa una cantidad entera mayor a 0.");
                return;
            }

            try
            {
                IsBusy = true;

                var nuevoMovimiento = new MovimientoInventario
                {
                    IdProducto = Producto.IdProducto,
                    TipoMovimiento = TipoMovimientoSeleccionado,
                    Cantidad = cantidad,
                    FechaMovimiento = FechaMovimiento,
                    Observaciones = string.IsNullOrWhiteSpace(ObservacionesMovimiento)
                        ? $"{TipoMovimientoSeleccionado} manual de bodega"
                        : ObservacionesMovimiento.Trim()
                };

                await _dbService.RegistrarMovimientoAsync(nuevoMovimiento);

                CantidadMovimientoText = string.Empty;
                ObservacionesMovimiento = string.Empty;
                FechaMovimiento = DateTime.Now;

                IsBusy = false;
                await LoadDetalleAsync();
                await ShowAlertAsync("Movimiento Registrado", "El stock se actualizó correctamente.");
            }
            catch (InvalidOperationException ex)
            {
                await ShowAlertAsync("Stock Insuficiente", ex.Message);
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error", $"No se pudo registrar el movimiento: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task EditarProductoAsync()
        {
            if (Producto is null) return;
            await Shell.Current.GoToAsync($"ProductoFormPage?IdProducto={Producto.IdProducto}");
        }

        [RelayCommand]
        private async Task EliminarProductoAsync()
        {
            if (IsBusy || Producto is null) return;

            bool confirmar = await ShowConfirmAsync(
                "Eliminar Producto",
                $"¿Estás seguro de eliminar '{Producto.Nombre}' y todo su historial de movimientos? Esta acción no se puede deshacer.",
                "Eliminar",
                "Cancelar");

            if (!confirmar) return;

            try
            {
                IsBusy = true;
                await _dbService.DeleteProductoAsync(Producto);
                await ShowAlertAsync("Eliminado", "El producto fue eliminado de la base de datos.");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Error al Eliminar", $"Ocurrió un problema: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
