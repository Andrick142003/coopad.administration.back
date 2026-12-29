using Coopad.Administration.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Coopad.Administration.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProvisionsController : ControllerBase
    {
        private readonly IProvisionsService _service;


        public ProvisionsController(IProvisionsService service)
        {
            _service = service;
        }




        [HttpGet]
        [Authorize]
        public async Task<ActionResult> getProvisions(DateTime c2_1, DateTime c2_2, string tipo) {



            var fecha_c02_1 = c2_1.ToString("MM/dd/yyyy") ?? "01/01/1900";

            var fecha_c02_2 = c2_2.ToString("MM/dd/yyyy") ?? "01/01/1900";



            var provisions = await _service.getProvisions(fecha_c02_1, fecha_c02_2, tipo);


                return Ok(provisions);
        
        }



        [HttpGet("exportar-cartera")]
        public async Task<IActionResult> exportarCartera()
        {
            var archivo = await _service.exportarReporteCartera();

            return File(
                archivo,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"reporte_cartera_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            );
        }






    }
}
