using Solicitud.DTO.Common;
using Solicitud.DTO.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Abstractions.IService
{
    public interface IUsuarioService
    {
        public Task<ResultDTO<string>> SpInsertUsuario(UsuarioRequest request);
        public Task<ResultDTO<AutenticarResponse>> SpAutenticar(string username, string password);
    }
}
