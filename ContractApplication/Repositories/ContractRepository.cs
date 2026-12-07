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
    class ContractRepository : IContractRepository
    {
        public Contract? GetContract(int contractId)
        {
            return Database.Instance.Query("contract as c")
                .Select(
                    "c.id",
                    "c.title",
                    "c.body",
                    "c.userId",
                    "c.status",
                    "c.createdAt"
                ).Where("c.id", contractId).FirstOrDefault<Contract>();
        }
        

    }
}
