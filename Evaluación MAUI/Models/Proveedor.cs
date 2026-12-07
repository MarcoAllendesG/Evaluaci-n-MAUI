using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Evaluación_MAUI.Models
{
    [Table("Proveedores")]
    public class Proveedor
    {
        [PrimaryKey, AutoIncrement]
        public int IdProveedor { get; set; }

        [MaxLength(150), NotNull]
        public string NombreEmpresa { get; set; } = string.Empty;

        [MaxLength(50)]
        public string TelefonoContacto { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Correo { get; set; } = string.Empty;

        public override string ToString() => NombreEmpresa;
    }
}
