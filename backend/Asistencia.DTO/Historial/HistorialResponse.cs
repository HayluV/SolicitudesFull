using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Historial
{
    public class HistorialResponse
    {
        public int CodigoSolicitud { get; set; }

        public string? UsuarioElimino { get; set; }
        public string Motivo { get; set; }
        
        public string? UsuarioSolicitante { get; set; }
        public string? Detalle { get; set; }
        
        public DateTime Date_Add { get; set; }

    }
}
