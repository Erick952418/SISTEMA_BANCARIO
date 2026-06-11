using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
        public class Cuenta
        {
            [Key]
            public int IdCuenta { get; set; }

            public string NumeroCuenta { get; set; }

            public string TipoCuenta { get; set; }

            public decimal Saldo { get; set; }

            public string Estado { get; set; }

            [ForeignKey("Cliente")]
            public int IdCliente { get; set; }

            public virtual Cliente Cliente { get; set; }

            public virtual ICollection<Movimiento> Movimientos { get; set; }
        } 
}
