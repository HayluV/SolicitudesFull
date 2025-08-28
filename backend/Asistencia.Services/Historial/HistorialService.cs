using Solicitud.Abstractions.IRepository;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Historial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Services.historial
{
    public class HistorialService : IHistorialService
    {
        private IHistorialRepository _historialrepositorio;
        public HistorialService(IHistorialRepository historialrepositorio)
        {
            _historialrepositorio = historialrepositorio;
        }

        public async Task<ResultDTO<HistorialResponse>> SpListHistorial()
        {
            return await this._historialrepositorio.SpListHistorial();
        }
    }
}
