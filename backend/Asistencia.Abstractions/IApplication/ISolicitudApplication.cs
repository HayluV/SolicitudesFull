using Solicitud.DTO.Common;
using Solicitud.DTO.Solicitud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Abstractions.IApplication
{
    public interface ISolicitudApplication
    {
        public Task<ResultDTO<string>> SpInsertSolicitud(SolicitudRequest request);
        public Task<ResultDTO<string>> SpUpdateSolicitud(int idSolicitud, SolicitudRequest request);
        public Task<ResultDTO<string>> SpDeleteSolicitud(int idSolicitud, int idUser, string motivo);
        public Task<ResultDTO<SolicitudResponse>> SpListSolicitud();
    }
}
