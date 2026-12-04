using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    internal class ContractController
    {
        private ContractRepository contractRepository;

        public ContractController()
        {
            contractRepository = new ContractRepository();
        }

        public Result GetContractById(int contractId)
        {
            try
            {
                var contract = contractRepository.FindById(contractId);

                if (contract == null)
                    return new Result(false, "Sopimusta ei löytynyt.");

                return new Result<Contract>(contract, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen haku epäonnistui.");
            }
        }

        public Result CreateContract(string title, int userId, List<ContractBlock> contractBlocks)
        {
            try
            {
                contractRepository.Create(title, userId, contractBlocks);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen luonti ei onnistunut, yritä uudelleen.");
            }
        }

        public Result EditContract(int contractId, string title, List<ContractBlock> contractBlocks)
        {
            try
            {
                contractRepository.Update(contractId, title, contractBlocks);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen muokkaus ei onnistunut, yritä uudelleen.");
            }
        }
    }
}
