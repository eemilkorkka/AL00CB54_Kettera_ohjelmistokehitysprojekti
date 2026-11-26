using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{   
    interface IContractBlockRepository
    {
        void Create(int contractId, string title, string body, int categoryId);
        void Copy();
        List<ContractBlock> GetAllByListingId(int id);
    }
}
