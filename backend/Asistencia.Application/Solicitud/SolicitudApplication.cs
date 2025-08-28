using Solicitud.Abstractions.IApplication;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Solicitud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Application.Solicitud
{
    public class SolicitudApplication : ISolicitudApplication
    {
        private ISolicitudService _solicitudService;
        public SolicitudApplication(ISolicitudService solicitudService)
        {
            this._solicitudService = solicitudService;
        }
        public async Task<ResultDTO<string>> SpDeleteSolicitud(int idSolicitud, int idUser, string motivo)
        {
            return await this._solicitudService.SpDeleteSolicitud(idSolicitud, idUser, motivo);
        }

        public async Task<ResultDTO<string>> SpInsertSolicitud(SolicitudRequest request)
        {
            return await this._solicitudService.SpInsertSolicitud(request);
        }

        public async Task<ResultDTO<SolicitudResponse>> SpListSolicitud()
        {
            return await this._solicitudService.SpListSolicitud();
        }

        public async Task<ResultDTO<string>> SpUpdateSolicitud(int idSolicitud, SolicitudRequest request)
        {
            return await this._solicitudService.SpUpdateSolicitud(idSolicitud, request);
        }
    }
}
