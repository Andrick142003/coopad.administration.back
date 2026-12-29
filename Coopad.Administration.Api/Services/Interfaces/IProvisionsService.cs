using Coopad.Administration.Api.Models;

namespace Coopad.Administration.Api.Services.Interfaces
{
    public interface IProvisionsService
    {


        Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo);

        Task<byte[]> exportarReporteCartera();






    }
}
