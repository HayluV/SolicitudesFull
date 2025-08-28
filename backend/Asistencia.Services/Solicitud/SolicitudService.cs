using Solicitud.Abstractions.IRepository;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Solicitud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Services.solicitud
{
    public class SolicitudService : ISolicitudService
    {
        private ISolicitudRepository _solicitudRepositorio;
        public SolicitudService(ISolicitudRepository solicitudRepositorio)
        {
            _solicitudRepositorio = solicitudRepositorio;
        }
        public async Task<ResultDTO<string>> SpDeleteSolicitud(int idSolicitud, int idUser, string motivo)
        {
            return await this._solicitudRepositorio.SpDeleteSolicitud(idSolicitud, idUser, motivo);
        }

        public async Task<ResultDTO<string>> SpInsertSolicitud(SolicitudRequest request)
        {
            return await this._solicitudRepositorio.SpInsertSolicitud(request);
        }

        public async Task<ResultDTO<SolicitudResponse>> SpListSolicitud()
        {
            return await this._solicitudRepositorio.SpListSolicitud();
        }

        public async Task<ResultDTO<string>> SpUpdateSolicitud(int idSolicitud, SolicitudRequest request)
        {
            return await this._solicitudRepositorio.SpUpdateSolicitud(idSolicitud, request);
        }
    }
}
