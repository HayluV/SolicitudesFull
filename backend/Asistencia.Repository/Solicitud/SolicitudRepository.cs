using Azure.Core;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Solicitud.Abstractions.IRepository;
using Solicitud.DTO.Common;
using Solicitud.DTO.Historial;
using Solicitud.DTO.Solicitud;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitud.Repository.Solicitud
{
    public class SolicitudRepository : ISolicitudRepository
    {
        private string conexion = "";
        public SolicitudRepository(IConfiguration configuracion)
        {
            this.conexion = configuracion.GetConnectionString("connection");
        }
        public async Task<ResultDTO<string>> SpDeleteSolicitud(int idSolicitud, int idUser, string motivo)
        {
            ResultDTO<string> result = new ResultDTO<string>();
            try
            {
                using (SqlConnection cn = new SqlConnection(this.conexion))
                {
                    string nombreprocedimiento = "spDeleteSolicitud";
                    SqlCommand cmd = new SqlCommand(nombreprocedimiento, cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetros de entrada
                    cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);
                    cmd.Parameters.AddWithValue("@idUser", idUser);
                    cmd.Parameters.AddWithValue("@motivo", motivo);

                    // Parámetros de salida
                    var parFlag = cmd.Parameters.Add("@flag", SqlDbType.Int);
                    parFlag.Direction = ParameterDirection.Output;

                    var parMensaje = cmd.Parameters.Add("@mensaje", SqlDbType.VarChar, 200);
                    parMensaje.Direction = ParameterDirection.Output;

                    await cn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    result.Item = idSolicitud.ToString();
                    result.IsSuccess = (Convert.ToInt32(parFlag.Value) == 1);
                    result.Message = parMensaje.Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                result.MessageException = ex.Message;
                result.IsSuccess = false;
            }

            return result;
        }

        public async Task<ResultDTO<string>> SpInsertSolicitud(SolicitudRequest request)
        {
            ResultDTO<string> result = new ResultDTO<string>();
            try
            {
                SqlConnection cn = new SqlConnection(this.conexion);
                string sp = "spInsertSolicitud";
                SqlCommand cmd = new SqlCommand(sp, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idUser", request.IdUser);
                cmd.Parameters.AddWithValue("@detalle", request.Detalle);

                var parFlag = cmd.Parameters.Add("@flag", System.Data.SqlDbType.Int);
                parFlag.Direction = System.Data.ParameterDirection.Output;

                var parMensaje = cmd.Parameters.Add("@mensaje", System.Data.SqlDbType.VarChar, 200);
                parMensaje.Direction = System.Data.ParameterDirection.Output;

                cn.Open();
                int respuesta = await cmd.ExecuteNonQueryAsync();
                cn.Close();

                result.Item = Convert.ToString(request.IdUser);
                result.IsSuccess = parFlag.Value.ToString() == "1" ? true : false;
                result.Message = parMensaje.Value.ToString();
            }
            catch (Exception ex)
            {
                result.MessageException = ex.Message;
                result.IsSuccess = false;
            }
            return result;
        }

        public async Task<ResultDTO<SolicitudResponse>> SpListSolicitud()
        {
            ResultDTO<SolicitudResponse> resultDTO = new ResultDTO<SolicitudResponse>();
            List<SolicitudResponse> lista = new List<SolicitudResponse>();
            try
            {
                SqlConnection cn = new SqlConnection(conexion);
                DynamicParameters parametros = new DynamicParameters();

                lista = (List<SolicitudResponse>)await cn.QueryAsync<SolicitudResponse>("spListSolicitud", parametros, commandType: System.Data.CommandType.StoredProcedure);

                resultDTO.IsSuccess = lista.Count > 0 ? true : false;
                resultDTO.Message = lista.Count > 0 ? "Informacion encontrada" : "No se encuentra informacion";
                resultDTO.Data = lista.ToList();
            }
            catch (Exception e)
            {
                resultDTO.IsSuccess = false;
                resultDTO.MessageException = e.Message;
            }
            return resultDTO;
        }

        public async Task<ResultDTO<string>> SpUpdateSolicitud(int idSolicitud, SolicitudRequest request)
        {
            ResultDTO<string> result = new ResultDTO<string>();
            try
            {
                SqlConnection cn = new SqlConnection(this.conexion);
                string sp = "spUpdateSolicitud";
                SqlCommand cmd = new SqlCommand(sp, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);
                cmd.Parameters.AddWithValue("@idUser", request.IdUser);
                cmd.Parameters.AddWithValue("@detalle", request.Detalle);

                var parFlag = cmd.Parameters.Add("@flag", System.Data.SqlDbType.Int);
                parFlag.Direction = System.Data.ParameterDirection.Output;

                var parMensaje = cmd.Parameters.Add("@mensaje", System.Data.SqlDbType.VarChar, 200);
                parMensaje.Direction = System.Data.ParameterDirection.Output;

                cn.Open();
                int respuesta = await cmd.ExecuteNonQueryAsync();
                cn.Close();

                result.Item = Convert.ToString(request.IdUser);
                result.IsSuccess = parFlag.Value.ToString() == "1" ? true : false;
                result.Message = parMensaje.Value.ToString();
            }
            catch (Exception ex)
            {
                result.MessageException = ex.Message;
                result.IsSuccess = false;
            }
            return result;
        }
    }
}
