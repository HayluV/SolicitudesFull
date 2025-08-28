using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Solicitud.Abstractions.IApplication;
using Solicitud.DTO.Solicitud;

namespace Solicitud.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SolicitudController:Controller
    {
        private ISolicitudApplication _sApplication;
        public SolicitudController(ISolicitudApplication sApplication)
        {
            this._sApplication = sApplication;
        }

        [HttpGet]
        [Route("SpList")]
        public async Task<ActionResult> SpLista()
        {
            try
            {
                var result = await this._sApplication.SpListSolicitud();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        [Route("SpCreate")]
        public async Task<ActionResult> SpInserta(SolicitudRequest request)
        {
            try
            {

                var result = await this._sApplication.SpInsertSolicitud(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("SpUpdate")]
        public async Task<ActionResult> SpUpdateSolicitud(int idSolicitud, SolicitudRequest request)
        {
            try
            {

                var result = await this._sApplication.SpUpdateSolicitud(idSolicitud, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete]
        [Route("SpDelete")]
        public async Task<ActionResult> SpElimina(int idSolicitud, int idUser, string motivo)
        {

            try
            {
                var result = await this._sApplication.SpDeleteSolicitud(idSolicitud, idUser,motivo);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}
