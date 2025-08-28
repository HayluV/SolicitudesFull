using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.DTO.Usuario
{
    public class UsuarioResponse
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public DateTime DateAdd { get; set; }

        public DateTime DateUpdate { get; set; }

        public bool? Status { get; set; }

    }
}
