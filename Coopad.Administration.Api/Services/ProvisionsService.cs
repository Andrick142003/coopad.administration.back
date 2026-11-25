using Coopad.Administration.Api.Models;
using Coopad.Administration.Api.Repositories.Interfaces;
using Coopad.Administration.Api.Services.Interfaces;

namespace Coopad.Administration.Api.Services
{
    public class ProvisionsService : IProvisionsService
    {


        private readonly IProvisionsRepository _repository;



        public ProvisionsService(IProvisionsRepository repository) {

            _repository = repository;
        
        }


        public async Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo) {
        
        
            var provisions = await _repository.getProvisions(c2_1, c2_2, tipo);


            return provisions;
        
        
        }



    }
}
