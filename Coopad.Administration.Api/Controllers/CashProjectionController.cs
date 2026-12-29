using Coopad.Administration.Api.DTOs.Requests;
using Coopad.Administration.Api.DTOs.Responses;
using Coopad.Administration.Api.Models;
using Coopad.Administration.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Coopad.Administration.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CashFlowProjectionController : ControllerBase
    {
        private readonly ICashFlowProjectionService _service;

        public CashFlowProjectionController(
            ICashFlowProjectionService service)
        {
            _service = service;
        }



        [HttpGet("{id:int}")]
        public async Task<ActionResult<CashFlowProjectionResponse>> GetById(
            int id)
        {
            var projection = await _service.GetByIdAsync(id);

            if (projection == null)
            {
                return NotFound(new
                {
                    message = "No se encontró la proyección de flujo de caja."
                });
            }

            return Ok(projection);
        }


        [HttpPost]
        public async Task<ActionResult<CashFlowProjectionResponse>> Create(
            CreateCashFlowProjectionRequest request)
        {
            var projection = await _service.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = projection.Id },
                projection);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CashFlowProjectionResponse>> Update(
            int id,
            UpdateCashFlowProjectionRequest request)
        {
            var projection = await _service.UpdateAsync(id, request);

            if (projection == null)
            {
                return NotFound(new
                {
                    message = "No se encontró la proyección de flujo de caja."
                });
            }

            return Ok(projection);
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "No se encontró la proyección de flujo de caja."
                });
            }

            return NoContent();
        }



        [HttpGet]
        public async Task<ActionResult> getCashflow(int anio, int mes, int semana, string tipo)
        {
            var fechas = await _service.GetDatesCoreMovAsync(anio, mes, semana);

            var traeIngresos = tipo == "INGRESOS" || tipo == "CONSOLIDADO";
            var traeEgresos = tipo == "EGRESOS" || tipo == "CONSOLIDADO";

            var ing = traeIngresos
                ? await LoadDictionary(anio, mes, semana, "INGRESOS")
                : new Dictionary<string, CashFlowProjectionResponse>();

            var egr = traeEgresos
                ? await LoadDictionary(anio, mes, semana, "EGRESOS")
                : new Dictionary<string, CashFlowProjectionResponse>();

            decimal P(Dictionary<string, CashFlowProjectionResponse> d, string k) =>
                d.TryGetValue(k, out var i) ? i.Proyeccion ?? 0m : 0m;

            decimal S(Dictionary<string, CashFlowProjectionResponse> d, string k) =>
                d.TryGetValue(k, out var i) ? i.SaldoActual ?? 0m : 0m;

            decimal SI(Dictionary<string, CashFlowProjectionResponse> d, string k) =>
                d.TryGetValue(k, out var i) ? i.SaldoInicial ?? 0m : 0m;

            var request = new CashFlowRequestDto
            {
                // ---------- INGRESOS (desde ing) 
                ProyeccionDp = P(ing, "depositos_vista"),
                ProyeccionPf = P(ing, "depositos_pf"),
                ProyeccionSpi = P(ing, "transferencia_spi"),
                ProyeccionSocios = P(ing, "aporte_socios"),
                ProyeccionPa = P(ing, "pago_agil"),
                ProyeccionCancelacionInversiones = P(ing, "cancelacion_inversiones"),
                ProyeccionPrestamosExternos = P(ing, "prestamos_externos"),
                ProyeccionRecuperacionCartera = P(ing, "recuperacion_cartera"),

                SaldoCancelacionInversiones = S(ing, "cancelacion_inversiones"),
                SaldoPrestamosExternos = S(ing, "prestamos_externos"),
                SaldoRecuperacionCartera = S(ing, "recuperacion_cartera"),

                SaldoInicialDp = SI(ing, "depositos_vista"),
                SaldoInicialPf = SI(ing, "depositos_pf"),
                SaldoInicialSpi = SI(ing, "transferencia_spi"),
                SaldoInicialSocios = SI(ing, "aporte_socios"),
                SaldoInicialPa = SI(ing, "pago_agil"),
                SaldoInicialCancelacionInversiones = SI(ing, "cancelacion_inversiones"),
                SaldoInicialPrestamosExternos = SI(ing, "prestamos_externos"),
                SaldoInicialRecuperacionCartera = SI(ing, "recuperacion_cartera"),

                // ---------- EGRESOS (desde egr) 
                ProyeccionDpEgreso = P(egr, "depositos_vista"),
                ProyeccionSpiEgreso = P(egr, "transferencia_spi"),
                ProyeccionActivacionInversiones = P(egr, "activacion_inversiones"),
                ProyeccionPagosCredito = P(egr, "pagos_credito"),
                ProyeccionProveedores = P(egr, "pago_proveedores"),
                ProyeccionCancelacionPf = P(egr, "cancelacion_pf"),
                ProyeccionCancelacionAporteSocios = P(egr, "cancelacion_aporte_socios"),
                ProyeccionColocacionCreditos = P(egr, "colocacion_creditos"),

                SaldoActivacionInversiones = S(egr, "activacion_inversiones"),
                SaldoPagosCredito = S(egr, "pagos_credito"),
                SaldoProveedores = S(egr, "pago_proveedores"),
                SaldoCancelacionPf = S(egr, "cancelacion_pf"),
                SaldoCancelacionAporteSocios = S(egr, "cancelacion_aporte_socios"),
                SaldoColocacionCreditos = S(egr, "colocacion_creditos"),

                SaldoInicialDpEgreso = SI(egr, "depositos_vista"),
                SaldoInicialSpiEgreso = SI(egr, "transferencia_spi"),
                SaldoInicialActivacionInversiones = SI(egr, "activacion_inversiones"),
                SaldoInicialPagosCredito = SI(egr, "pagos_credito"),
                SaldoInicialProveedores = SI(egr, "pago_proveedores"),
                SaldoInicialCancelacionPf = SI(egr, "cancelacion_pf"),
                SaldoInicialCancelacionAporteSocios = SI(egr, "cancelacion_aporte_socios"),
                SaldoInicialColocacionCreditos = SI(egr, "colocacion_creditos"),

                Tipo = tipo,
                FechaInicio = fechas?.FechaInicio?.ToString("MM/dd/yyyy") ?? "01/01/1900",
                FechaFin = fechas?.FechaFin?.ToString("MM/dd/yyyy") ?? "01/01/1900"
            };

            var cashFlow = await _service.GetCashFlowSp(request);
            return Ok(cashFlow);
        }

        private async Task<Dictionary<string, CashFlowProjectionResponse>> LoadDictionary(
            int anio, int mes, int semana, string tipo)
        {
            var list = await _service.GetAllAsync(anio, mes, semana, tipo);

            return list
                .GroupBy(x => x.TipoSaldo)
                .ToDictionary(g => g.Key, g => g.First());
        }



        [HttpPost("createDates")]
        public async Task<IActionResult> Create(
         [FromBody] List<CreateCashFlowDateRequest> request)
        {
            await _service.CreateDateAsync(request);

            return Ok();
        }



        [HttpGet("ListFechas")]
        public async Task<IActionResult> GetDates(
        [FromQuery] int anio,
        [FromQuery] int mes,
        CancellationToken cancellationToken)
        {
            var result = await _service.GetDatesAsync(
                anio,
                mes,
                cancellationToken);

            return Ok(result);
        }





        [HttpGet("ListCashFlowRegister")]
        public async Task<IActionResult> Get(
        [FromQuery] int anio,
        [FromQuery] int mes,
        [FromQuery] int semana,
        [FromQuery] string tipoSaldo,
        [FromQuery] string tipo,
        CancellationToken cancellationToken)
        {
            var result = await _service.GetAsync(
                anio,
                mes,
                semana,
                tipoSaldo,
                tipo,
                cancellationToken);

            return Ok(result);
        }


    }
}
