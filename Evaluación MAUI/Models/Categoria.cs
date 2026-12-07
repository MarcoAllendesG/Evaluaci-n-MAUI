using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Evaluación_MAUI.Models
{
    [Table("Categorias")]
    public class Categoria
    {
        [PrimaryKey, AutoIncrement]
        public int IdCategoria { get; set; }

        [MaxLength(100), NotNull]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Descripcion { get; set; } = string.Empty;

        public bool EsActiva { get; set; } = true;

        public override string ToString() => Nombre;
    }
}