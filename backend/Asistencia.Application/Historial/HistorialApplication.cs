using Solicitud.Abstractions.IApplication;
using Solicitud.Abstractions.IService;
using Solicitud.DTO.Common;
using Solicitud.DTO.Historial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Application.Historial
{
    public class HistorialApplication : IHistorialApplication
    {
        private IHistorialService _historialService;
        public HistorialApplication(IHistorialService historialService)
        {
            this._historialService = historialService;
        }
        public async Task<ResultDTO<HistorialResponse>> SpListHistorial()
        {
            return await this._historialService.SpListHistorial();
        }
    }
}
