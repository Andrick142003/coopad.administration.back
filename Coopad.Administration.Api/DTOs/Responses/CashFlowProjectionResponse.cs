namespace Coopad.Administration.Api.DTOs.Responses
{
    public class CashFlowProjectionResponse
    {
        public int? Id { get; set; }

        public int? Anio { get; set; }

        public int? Mes { get; set; }

        public int? Semana { get; set; }

        public string? TipoSaldo { get; set; } = string.Empty;

        public string? Tipo { get; set; } = string.Empty;

        public decimal? SaldoInicial { get; set; }

        public decimal? Proyeccion { get; set; }

        public decimal? SaldoActual { get; set; }




    }
}
