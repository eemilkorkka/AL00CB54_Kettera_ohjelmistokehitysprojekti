using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    internal class ContractBlockController
    {
        private ContractBlockRepository contractBlockRepo;

        public ContractBlockController()
        {
            contractBlockRepo = new ContractBlockRepository();
        }

        public Result CreateNewContractBlock(int contractId, string title, string body, int categoryId)
        {
            try
            {
                contractBlockRepo.Create(contractId, title, body, categoryId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe uutta sopimuspalikkaa luodessa.");
            }
        }
    }
}
