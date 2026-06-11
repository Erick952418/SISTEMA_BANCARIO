using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Entidades
{
    public class Auditoria
    {
        [Key]
        public long IdAuditoria { get; set; }

        public string UsuarioSistema { get; set; }

        public string TablaAfectada { get; set; }

        public string Operacion { get; set; }

        public DateTime Fecha { get; set; }

        public string Registro { get; set; }
    }
}
