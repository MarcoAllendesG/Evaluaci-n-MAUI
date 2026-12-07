using Evaluación_MAUI.Models;
using SQLite;

namespace Evaluación_MAUI.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public string DbPath => Path.Combine(FileSystem.AppDataDirectory, "bodega_inventario.db3");

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(DbPath,
                SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<Categoria>();
            await _database.CreateTableAsync<Proveedor>();
            await _database.CreateTableAsync<Producto>();
            await _database.CreateTableAsync<MovimientoInventario>();

            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            if (_database is null) return;

            var countCategorias = await _database.Table<Categoria>().CountAsync();
            if (countCategorias > 0)
                return;

            var categorias = new List<Categoria>
            {
                new() { Nombre = "Electrónica", Descripcion = "Computadores, consolas y accesorios", EsActiva = true },
                new() { Nombre = "Herramientas", Descripcion = "Todo tipo de maquinaria y equipo de construcción o industrial", EsActiva = true },
                new() { Nombre = "Insumos de Embalaje", Descripcion = "Cajas, cintas y material de oficina", EsActiva = true }
            };
            await _database.InsertAllAsync(categorias);

            var proveedores = new List<Proveedor>
            {
                new() { NombreEmpresa = "TechandFun S.A.", TelefonoContacto = "+56 9 8765 4321", Correo = "ventas@techandfun.cl" },
                new() { NombreEmpresa = "Ferretería Toro del Norte", TelefonoContacto = "+56 9 7654 3210", Correo = "contacto@ferretoro.cl" },
                new() { NombreEmpresa = "Empaques embalajon", TelefonoContacto = "+56 9 6543 2109", Correo = "pedidos@empaquesembalajon.cl" }
            };
            await _database.InsertAllAsync(proveedores);

            var catList = await _database.Table<Categoria>().ToListAsync();
            var provList = await _database.Table<Proveedor>().ToListAsync();

            var productos = new List<Producto>
            {
                new()
                {
                    CodigoSKU = "ELEC-001",
                    Nombre = "Monitor OLED 27 Pulgadas",
                    Notas = "Panel OLED de resolución 2K para una gran calidad de imagen",
                    PrecioUnitario = 300000m,
                    StockActual = 15,
                    StockMinimo = 5,
                    EstaActivo = true,
                    IdCategoria = catList[0].IdCategoria,
                    IdProveedor = provList[0].IdProveedor
                },
                new()
                {
                    CodigoSKU = "ELEC-002",
                    Nombre = "Teclado Mecánico Inalámbrico",
                    Notas = "Switch rojo, batería recargable USB-C",
                    PrecioUnitario = 45000m,
                    StockActual = 3,
                    StockMinimo = 5,
                    EstaActivo = true,
                    IdCategoria = catList[0].IdCategoria,
                    IdProveedor = provList[0].IdProveedor
                },
                new()
                {
                    CodigoSKU = "HERR-105",
                    Nombre = "Taladro de 1000 revoluciones",
                    Notas = "Incluye maletín y juego de brocas",
                    PrecioUnitario = 77000m,
                    StockActual = 8,
                    StockMinimo = 4,
                    EstaActivo = true,
                    IdCategoria = catList[1].IdCategoria,
                    IdProveedor = provList[1].IdProveedor
                },
                new()
                {
                    CodigoSKU = "EMB-302",
                    Nombre = "Huincha Aisladora",
                    Notas = "Uso industrial de alta resistencia",
                    PrecioUnitario = 12500m,
                    StockActual = 2,
                    StockMinimo = 10,
                    EstaActivo = true,
                    IdCategoria = catList[2].IdCategoria,
                    IdProveedor = provList[2].IdProveedor
                }
            };
            await _database.InsertAllAsync(productos);

            var prodList = await _database.Table<Producto>().ToListAsync();

            var movimientos = new List<MovimientoInventario>
            {
                new() { TipoMovimiento = "Entrada", Cantidad = 15, FechaMovimiento = DateTime.Now.AddDays(-5), Observaciones = "Recepción orden de compra #101", IdProducto = prodList[0].IdProducto },
                new() { TipoMovimiento = "Entrada", Cantidad = 10, FechaMovimiento = DateTime.Now.AddDays(-4), Observaciones = "Ingreso inicial de bodega", IdProducto = prodList[1].IdProducto },
                new() { TipoMovimiento = "Salida", Cantidad = 7, FechaMovimiento = DateTime.Now.AddDays(-1), Observaciones = "Despacho a sucursal centro", IdProducto = prodList[1].IdProducto },
                new() { TipoMovimiento = "Entrada", Cantidad = 8, FechaMovimiento = DateTime.Now.AddDays(-2), Observaciones = "Reposición mensual", IdProducto = prodList[2].IdProducto }
            };
            await _database.InsertAllAsync(movimientos);
        }

        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            await InitAsync();
            return await _database!.Table<Categoria>().Where(c => c.EsActiva).ToListAsync();
        }

        public async Task<List<Proveedor>> GetProveedoresAsync()
        {
            await InitAsync();
            return await _database!.Table<Proveedor>().ToListAsync();
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            await InitAsync();
            var productos = await _database!.Table<Producto>().ToListAsync();
            var categorias = await _database.Table<Categoria>().ToListAsync();
            var proveedores = await _database.Table<Proveedor>().ToListAsync();

            foreach (var prod in productos)
            {
                prod.NombreCategoria = categorias.FirstOrDefault(c => c.IdCategoria == prod.IdCategoria)?.Nombre ?? "Sin Categoría";
                prod.NombreProveedor = proveedores.FirstOrDefault(p => p.IdProveedor == prod.IdProveedor)?.NombreEmpresa ?? "Sin Proveedor";
            }

            return productos;
        }

        public async Task<Producto?> GetProductoByIdAsync(int idProducto)
        {
            await InitAsync();
            var prod = await _database!.Table<Producto>().FirstOrDefaultAsync(p => p.IdProducto == idProducto);
            if (prod is not null)
            {
                var cat = await _database.Table<Categoria>().FirstOrDefaultAsync(c => c.IdCategoria == prod.IdCategoria);
                var prov = await _database.Table<Proveedor>().FirstOrDefaultAsync(p => p.IdProveedor == prod.IdProveedor);
                prod.NombreCategoria = cat?.Nombre ?? "Sin Categoría";
                prod.NombreProveedor = prov?.NombreEmpresa ?? "Sin Proveedor";
            }
            return prod;
        }

        public async Task SaveProductoAsync(Producto producto)
        {
            await InitAsync();

            var existente = await _database!.Table<Producto>()
                .FirstOrDefaultAsync(p => p.CodigoSKU.ToLower() == producto.CodigoSKU.ToLower() && p.IdProducto != producto.IdProducto);

            if (existente is not null)
                throw new InvalidOperationException($"El código SKU '{producto.CodigoSKU}' ya está asignado a otro producto.");

            if (producto.IdProducto == 0)
            {
                await _database.InsertAsync(producto);
            }
            else
            {
                await _database.UpdateAsync(producto);
            }
        }

        public async Task DeleteProductoAsync(Producto producto)
        {
            await InitAsync();

            var movimientos = await _database!.Table<MovimientoInventario>()
                .Where(m => m.IdProducto == producto.IdProducto)
                .ToListAsync();

            foreach (var mov in movimientos)
            {
                await _database.DeleteAsync(mov);
            }

            await _database.DeleteAsync(producto);
        }

        public async Task<List<MovimientoInventario>> GetMovimientosPorProductoAsync(int idProducto)
        {
            await InitAsync();
            return await _database!.Table<MovimientoInventario>()
                .Where(m => m.IdProducto == idProducto)
                .OrderByDescending(m => m.FechaMovimiento)
                .ToListAsync();
        }

        public async Task<List<MovimientoInventario>> GetAllMovimientosAsync()
        {
            await InitAsync();
            var movimientos = await _database!.Table<MovimientoInventario>()
                .OrderByDescending(m => m.FechaMovimiento)
                .ToListAsync();
            var productos = await _database.Table<Producto>().ToListAsync();

            foreach (var mov in movimientos)
            {
                mov.NombreProducto = productos.FirstOrDefault(p => p.IdProducto == mov.IdProducto)?.Nombre ?? "Producto Eliminado";
            }

            return movimientos;
        }

        public async Task RegistrarMovimientoAsync(MovimientoInventario movimiento)
        {
            await InitAsync();

            var producto = await _database!.Table<Producto>()
                .FirstOrDefaultAsync(p => p.IdProducto == movimiento.IdProducto);

            if (producto is null)
                throw new InvalidOperationException("El producto asociado no existe.");

            if (movimiento.TipoMovimiento == "Salida" && producto.StockActual < movimiento.Cantidad)
            {
                throw new InvalidOperationException($"Stock insuficiente. Disponible: {producto.StockActual} unidades.");
            }

            if (movimiento.TipoMovimiento == "Entrada")
                producto.StockActual += movimiento.Cantidad;
            else
                producto.StockActual -= movimiento.Cantidad;

            await _database.InsertAsync(movimiento);
            await _database.UpdateAsync(producto);
        }
    }
}