using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;


namespace ContractApplication.Repositories.Interfaces
{
    internal interface IContractRepository
    {
        public Contract? GetContract(int contractId);
    }
}
