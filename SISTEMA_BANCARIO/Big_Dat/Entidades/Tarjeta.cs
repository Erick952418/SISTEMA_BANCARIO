using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
    public class Tarjeta
    {
        [Key]
        public int IdTarjeta { get; set; }

        public string NumeroTarjeta { get; set; }

        public string TipoTarjeta { get; set; }

        public decimal LimiteCredito { get; set; }

        public decimal SaldoUtilizado { get; set; }

        public string Estado { get; set; }

        [ForeignKey("Cliente")]
        public int IdCliente { get; set; }

        public virtual Cliente Cliente { get; set; }
    }
}
