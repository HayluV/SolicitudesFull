using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Solicitud.Abstractions.IRepository;
using Solicitud.DTO.Common;
using Solicitud.DTO.Historial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Repository.Historial
{
    public class HistorialRepository : IHistorialRepository
    {
        private string conexion = "";
        public HistorialRepository(IConfiguration configuracion)
        {
            this.conexion = configuracion.GetConnectionString("connection");
        }
        public async Task<ResultDTO<HistorialResponse>> SpListHistorial()
        {
            ResultDTO<HistorialResponse> resultDTO = new ResultDTO<HistorialResponse>();
            List<HistorialResponse> lista = new List<HistorialResponse>();
            try
            {
                SqlConnection cn = new SqlConnection(conexion);
                DynamicParameters parametros = new DynamicParameters();
   
                lista = (List<HistorialResponse>)await cn.QueryAsync<HistorialResponse>("spListHistorial",parametros, commandType: System.Data.CommandType.StoredProcedure);

                resultDTO.IsSuccess = lista.Count > 0 ? true : false;
                resultDTO.Message = lista.Count > 0 ? "Informacion encontrada" : "No se encuentra informacion";
                resultDTO.Data = lista.ToList();
            }
            catch (Exception e)
            {
                resultDTO.IsSuccess = false;
                resultDTO.MessageException=e.Message;
            }
            return resultDTO;
        }
    }
}
