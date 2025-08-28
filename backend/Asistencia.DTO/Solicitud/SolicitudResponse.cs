using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Solicitud
{
    public class SolicitudResponse
    {
        public int Id { get; set; }

        public string Username { get; set; }
        public bool? Modifico { get; set; }
        public string Detalle { get; set; }

        public DateTime Date_add { get; set; }
    }
}
