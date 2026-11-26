using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using SqlKata.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories
{
    class ContractBlockRepository : IContractBlockRepository
    {
        public void Copy()
        {
            throw new NotImplementedException();
        }

        public void Create(int contractId, string title, string body, int categoryId)
        {
            Database.Instance.Query("contract_block").Insert(new
            {
                title,
                body,
                contractId,
                categoryId
            });
        }

        public List<ContractBlock> GetAllByListingId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
