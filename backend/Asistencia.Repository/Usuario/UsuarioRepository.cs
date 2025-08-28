using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Solicitud.Abstractions.IRepository;
using Solicitud.DTO.Common;
using Solicitud.DTO.Usuario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Solicitud.Repository.Usuario
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private string conexion = "";
        public UsuarioRepository(IConfiguration configuracion)
        {
            this.conexion = configuracion.GetConnectionString("connection");
        }

        public async Task<ResultDTO<AutenticarResponse>> SpAutenticar(string username, string password)
        {
            ResultDTO<AutenticarResponse> result = new ResultDTO<AutenticarResponse>();
            try
            {
                using (SqlConnection cn = new SqlConnection(this.conexion))
                using (SqlCommand cmd = new SqlCommand("spAutenticar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    var outputMensaje = new SqlParameter("@mensaje", SqlDbType.VarChar, 200)
                    {
                        Direction = ParameterDirection.Output
                    };
                    var outputFlag = new SqlParameter("@flag", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    var outputIdUser = new SqlParameter("@idUser", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };

                    cmd.Parameters.Add(outputMensaje);
                    cmd.Parameters.Add(outputFlag);
                    cmd.Parameters.Add(outputIdUser);

                    await cn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();

                    var loginItem = new AutenticarResponse
                    {
                        IdUser = (int?)outputIdUser.Value ?? 0,
                        Username = username,
                        Password = null,
                        Mensaje = outputMensaje.Value.ToString(),
                        Flag = (int)outputFlag.Value
                    };

                    result.IsSuccess = loginItem.Flag == 1;
                    result.Message = loginItem.Mensaje;
                    result.Item = loginItem;
                }
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = "Error en autenticación";
                result.MessageException = ex.Message;
            }

            return result;
        }

        public async Task<ResultDTO<string>> SpInsertUsuario(UsuarioRequest request)
        {
            ResultDTO<string> result = new ResultDTO<string>();
            try
            {
                SqlConnection cn = new SqlConnection(this.conexion);
                string sp = "spInsertUsuario";
                SqlCommand cmd = new SqlCommand(sp, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", request.Username);
                cmd.Parameters.AddWithValue("@password", request.Password);

                var parFlag = cmd.Parameters.Add("@flag", System.Data.SqlDbType.Int);
                parFlag.Direction = System.Data.ParameterDirection.Output;

                var parMensaje = cmd.Parameters.Add("@mensaje", System.Data.SqlDbType.VarChar, 200);
                parMensaje.Direction = System.Data.ParameterDirection.Output;

                cn.Open();
                int respuesta = await cmd.ExecuteNonQueryAsync();
                cn.Close();

                result.Item = request.Username;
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
