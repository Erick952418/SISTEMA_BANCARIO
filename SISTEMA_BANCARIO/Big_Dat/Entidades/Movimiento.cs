using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
    public class Movimiento
    {
        [Key]
        public long IdMovimiento { get; set; }

        public DateTime FechaMovimiento { get; set; }

        public string TipoMovimiento { get; set; }

        public decimal Monto { get; set; }

        public string Descripcion { get; set; }

        [ForeignKey("Cuenta")]
        public int IdCuenta { get; set; }

        public virtual Cuenta Cuenta { get; set; }
    }
}
