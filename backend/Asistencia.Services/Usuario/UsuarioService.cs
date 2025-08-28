using Solicitud.Abstractions.IRepository;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Usuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Services.usuario
{
    public class UsuarioService : IUsuarioService
    {
        private IUsuarioRepository _usuariorepositorio;
        public UsuarioService(IUsuarioRepository userRepositorio)
        {
            this._usuariorepositorio = userRepositorio;
        }
        public async Task<ResultDTO<AutenticarResponse>> SpAutenticar(string username, string password)
        {
            return await this._usuariorepositorio.SpAutenticar(username, password);
        }

        public async Task<ResultDTO<string>> SpInsertUsuario(UsuarioRequest request)
        {
            return await this._usuariorepositorio.SpInsertUsuario(request);
        }
    }
}
