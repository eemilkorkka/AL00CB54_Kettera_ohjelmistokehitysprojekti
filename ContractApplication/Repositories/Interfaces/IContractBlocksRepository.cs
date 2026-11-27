using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{
    interface IContractBlocksRepository
    {
        List<ContractBlock> GetAll();

    }
}
