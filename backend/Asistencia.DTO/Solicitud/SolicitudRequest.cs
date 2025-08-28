using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Solicitud
{
    public class SolicitudRequest
    {
        public int Id { get; set; }

        public int? IdUser { get; set; }

        public string Detalle { get; set; }

        public DateTime DateAdd { get; set; }

        public DateTime DateUpdate { get; set; }

        public bool? Status { get; set; }
    }
}
