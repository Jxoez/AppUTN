using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class Factura
    {
        [Key]
        public int Id { get; set; } // PK
        public string NumeroFactura { get; set; }
        public string Autorizacion { get; set; }
        public string ClaveAcceso { get; set; }
        public DateTime FechaEmision { get; set; }
        public double Subtotal { get; set; }
        public double IVA { get; set; }
        public double Total { get; set; }
        public int ClienteId { get; set; } // FK
        public int ProveedorId { get; set; } // FK
        public Cliente? Cliente { get; set; } // Navigation property
        public Proveedor? Proveedor { get; set; } // Navigation property
        public List<FacturaDetalle>? FacturaDetalles { get; set; } // Navigation property
    }
}
