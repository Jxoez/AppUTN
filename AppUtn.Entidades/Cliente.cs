using System.ComponentModel.DataAnnotations;

namespace AppUtn.Entidades
{
    public class Cliente
    {
        [Key]       
        public int Id { get; set; } // PK
        public string RazonSocial { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string CedulaRUC { get; set; }
    }
}
