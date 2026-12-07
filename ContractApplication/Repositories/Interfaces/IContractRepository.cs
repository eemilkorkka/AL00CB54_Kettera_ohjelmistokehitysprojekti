using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;

<<<<<<< HEAD
namespace ContractApplication.Repositories.Interfaces
{
    interface IContractRepository
    {
        public Contract? FindById(int id);
        public void Create(string title, int userId, List<ContractBlock> contractBlocks);
        public void Update(int contractId, string title, List<ContractBlock> contractBlocks);
        public void UpdateStatus(int contractId, ContractStatus status);
        public List<UserWithInvitation> GetInternalUsersWithInvitations(int contractId);
        public List<Approver> GetApproversByContractId(int contractId);   
=======

namespace ContractApplication.Repositories.Interfaces
{
    internal interface IContractRepository
    {
        public Contract? GetContract(int contractId);
>>>>>>> d4db921d7ab0f6841e17601a6ac462591ec87f95
    }
}
