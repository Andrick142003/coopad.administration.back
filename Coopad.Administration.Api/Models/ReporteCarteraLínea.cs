using System.Drawing;

namespace Coopad.Administration.Api.Models
{
    public class ReporteCarteraLínea
    {
        public string? cliente { get; set; }
        public string? nombre { get; set; }
        public string? operacion { get; set; }
        public string? sector { get; set; }
        public string? oficina { get; set; }
        public string? estado { get; set; }
        public decimal? saldo_cap { get; set; }
        public decimal? saldo_cap_vig { get; set; }
        public decimal? saldo_cap_no_dev { get; set; }
        public decimal? saldo_cap_ven { get; set; }
        public decimal? saldo_cap_cas { get; set; }
        public decimal? saldo_cap_atrasado { get; set; }
        public int? dias_mora { get; set; }
        public string? fecha_desemblso { get; set; }
        public decimal? cuota_vencida { get; set; }
        public string? calificacion { get; set; }

    }
}
