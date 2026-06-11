using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
    public class VwResumenFinanciero
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string NumeroCuenta { get; set; }
        public decimal? Saldo { get; set; }
        public decimal? Prestamo { get; set; }
        public decimal? LimiteCredito { get; set; }
    }
}
