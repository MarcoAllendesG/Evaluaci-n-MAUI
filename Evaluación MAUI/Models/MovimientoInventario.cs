using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Evaluación_MAUI.Models
{
    [Table("MovimientosInventario")]
    public class MovimientoInventario
    {
        [PrimaryKey, AutoIncrement]
        public int IdMovimiento { get; set; }

        [MaxLength(20), NotNull]
        public string TipoMovimiento { get; set; } = "Entrada";

        public int Cantidad { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [MaxLength(250)]
        public string Observaciones { get; set; } = string.Empty;

        [Indexed]
        public int IdProducto { get; set; }

        [Ignore]
        public string NombreProducto { get; set; } = string.Empty;

        [Ignore]
        public string ColorTipo => TipoMovimiento == "Entrada" ? "#2E7D32" : "#C62828";
    }
}
