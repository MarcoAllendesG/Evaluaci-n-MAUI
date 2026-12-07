using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Evaluación_MAUI.Models
{
    [Table("Productos")]
    public class Producto
    {
        [PrimaryKey, AutoIncrement]
        public int IdProducto { get; set; }

        [MaxLength(50), Unique, NotNull]
        public string CodigoSKU { get; set; } = string.Empty;

        [MaxLength(150), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string Notas { get; set; } = string.Empty;

        public decimal PrecioUnitario { get; set; }

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        public bool EstaActivo { get; set; } = true;

        [Indexed]
        public int IdCategoria { get; set; }

        [Indexed]
        public int IdProveedor { get; set; }

        [Ignore]
        public string NombreCategoria { get; set; } = string.Empty;

        [Ignore]
        public string NombreProveedor { get; set; } = string.Empty;

        [Ignore]
        public decimal ValorTotalStock => PrecioUnitario * StockActual;

        [Ignore]
        public bool TieneStockCritico => StockActual <= StockMinimo;

        [Ignore]
        public string EstadoTexto => TieneStockCritico ? "Stock Crítico" : "Stock Óptimo";

        [Ignore]
        public string ColorEstado => TieneStockCritico ? "#D32F2F" : "#388E3C";

        public override string ToString() => $"{CodigoSKU} - {Nombre}";
    }
}
