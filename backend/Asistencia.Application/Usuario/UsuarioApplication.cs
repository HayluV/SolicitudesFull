using Solicitud.Abstractions.IApplication;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Application.Usuario
{
    public class UsuarioApplication : IUsuarioApplication
    {
        private IUsuarioService _userService;
        public UsuarioApplication(IUsuarioService usuarioService) {
            this._userService = usuarioService;
        }
        public async Task<ResultDTO<AutenticarResponse>> SpAutenticar(string username, string password)
        {
            return await this._userService.SpAutenticar(username,password);
        }

        public async Task<ResultDTO<string>> SpInsertUsuario(UsuarioRequest request)
        {
            return await this._userService.SpInsertUsuario(request);
        }
    }
}
