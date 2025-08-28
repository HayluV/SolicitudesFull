using Solicitud.DTO.Common;
using Solicitud.DTO.Historial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Abstractions.IRepository
{
    public interface IHistorialRepository
    {
        public Task<ResultDTO<HistorialResponse>> SpListHistorial();
    }
}
