using Coopad.Administration.Api.Models;

namespace Coopad.Administration.Api.Repositories.Interfaces
{
    public interface IProvisionsRepository
    {

        Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo);


        Task<List<ReporteCarteraLínea>> getCarteraLinea();

    }
}
