using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
        public class Prestamo
        {
            [Key]
            public int IdPrestamo { get; set; }

            public decimal Monto { get; set; }

            public decimal TasaInteres { get; set; }

            public int PlazoMeses { get; set; }

            public decimal CuotaMensual { get; set; }

            public string Estado { get; set; }

            public DateTime FechaPrestamo { get; set; }

            [ForeignKey("Cliente")]
            public int IdCliente { get; set; }

            public virtual Cliente Cliente { get; set; }
        }
    
}
