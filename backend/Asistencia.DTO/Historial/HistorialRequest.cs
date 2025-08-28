using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Historial
{
    public class HistorialRequest
    {
        public int Id { get; set; }

        public int? IdSolicitud { get; set; }

        public string Motivo { get; set; } 

        public int? IdUserDelete { get; set; }

        public DateTime DateAdd { get; set; }

        public bool? Status { get; set; }
    }
}
