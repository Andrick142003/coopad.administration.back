using Microsoft.Extensions.Options;

namespace Coopad.Administration.Api.Models
{
    public class Provisions
    {
        public string identificador { get; set; }

        public string? oficina { get; set; }
        public decimal saldo_estructura_c02_1 { get; set; }

        public decimal saldo_estructura_c02_2 { get; set; } 

        public decimal dferencia_estructuras { get; set; }
    }
}
