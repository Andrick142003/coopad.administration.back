namespace Coopad.Administration.Api.DTOs.Requests
{

    public class CashFlowRequestDto
    {

        public decimal ProyeccionDp { get; set; }
        public decimal ProyeccionPf { get; set; }
        public decimal ProyeccionSpi { get; set; }
        public decimal ProyeccionSocios { get; set; }
        public decimal ProyeccionPa { get; set; }
        public decimal ProyeccionCancelacionInversiones { get; set; }
        public decimal ProyeccionPrestamosExternos { get; set; }
        public decimal ProyeccionActivacionInversiones { get; set; }
        public decimal ProyeccionPagosCredito { get; set; }
        public decimal ProyeccionRecuperacionCartera { get; set; }
        public decimal ProyeccionProveedores { get; set; }
        public decimal ProyeccionCancelacionPf { get; set; }
        public decimal ProyeccionCancelacionAporteSocios { get; set; }
        public decimal ProyeccionColocacionCreditos { get; set; }
        public decimal? ProyeccionDpEgreso { get; set; }
        public decimal? ProyeccionSpiEgreso { get; set; }

        public decimal SaldoCancelacionInversiones { get; set; }
        public decimal SaldoPrestamosExternos { get; set; }
        public decimal SaldoActivacionInversiones { get; set; }
        public decimal SaldoPagosCredito { get; set; }
        public decimal SaldoRecuperacionCartera { get; set; }
        public decimal SaldoProveedores { get; set; }
        public decimal SaldoCancelacionPf { get; set; }
        public decimal SaldoCancelacionAporteSocios { get; set; }
        public decimal SaldoColocacionCreditos { get; set; }

        public decimal SaldoInicialDp { get; set; }
        public decimal SaldoInicialPf { get; set; }
        public decimal SaldoInicialSpi { get; set; }
        public decimal SaldoInicialSocios { get; set; }
        public decimal SaldoInicialPa { get; set; }
        public decimal SaldoInicialCancelacionInversiones { get; set; }
        public decimal SaldoInicialPrestamosExternos { get; set; }
        public decimal SaldoInicialActivacionInversiones { get; set; }
        public decimal SaldoInicialPagosCredito { get; set; }
        public decimal SaldoInicialRecuperacionCartera { get; set; }
        public decimal SaldoInicialProveedores { get; set; }
        public decimal SaldoInicialCancelacionPf { get; set; }
        public decimal SaldoInicialCancelacionAporteSocios { get; set; }
        public decimal SaldoInicialColocacionCreditos { get; set; }

        public decimal? SaldoInicialDpEgreso { get; set; }
        public decimal? SaldoInicialSpiEgreso { get; set; }

        public string Tipo { get; set; }
        public string FechaInicio { get; set; }
        public string FechaFin { get; set; }
    }

}
