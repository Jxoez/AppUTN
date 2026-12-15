using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class Producto
    {
        [Key]
        public int Id { get; set; } // PK
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string UnidadMedida { get; set; }
        public double Precio { get; set; }
        public double IVA { get; set; }
        public int Stock { get; set; }

        public string Clasificacion { get; set; }

    }
}
