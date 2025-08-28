using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Usuario
{
    public class AutenticarResponse
    {
        public int IdUser { get; set; }           
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Mensaje { get; set; } = "";
        public int Flag { get; set; }
    }
}
