using Microsoft.AspNetCore.Mvc;
using Solicitud.Abstractions.IApplication;

namespace Solicitud.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HistorialController:Controller
    {
        private IHistorialApplication _historialApplication;
        public HistorialController(IHistorialApplication hApplication)
        {
            this._historialApplication = hApplication;
        }

        [HttpGet]
        [Route("SpList")]
        public async Task<ActionResult> SpLista()
        {
            try
            {
                var result = await this._historialApplication.SpListHistorial();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
