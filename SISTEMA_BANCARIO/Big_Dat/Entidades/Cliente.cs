using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
   
        public class Cliente
        {
        [Key]
        public int IdCliente { get; set; }

        public string Cedula { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        // Estas columnas sí permiten NULL en la BD
        public string? Direccion { get; set; }

        public string? Telefono { get; set; }

        public string? Correo { get; set; }

        public DateTime FechaRegistro { get; set; }

        public virtual ICollection<Cuenta> Cuentas { get; set; }
            = new List<Cuenta>();

        public virtual ICollection<Prestamo> Prestamos { get; set; }
            = new List<Prestamo>();

        public virtual ICollection<Tarjeta> Tarjetas { get; set; }
            = new List<Tarjeta>();
    }
    
}
