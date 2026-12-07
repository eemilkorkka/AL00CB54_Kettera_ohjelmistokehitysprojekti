using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;

namespace ContractApplication.Repositories.Interfaces
{
    interface IContractRepository
    {
        public Contract? FindById(int id);
        public List<Contract> GetAll();
        public List<Contract> GetRentersContracts(int renterId);
        public List<ContractInvitation> GetInvitationsByUserId(int userId);
        public Contract Create(string title, int userId, List<ContractBlock> contractBlocks);
        public void Update(int contractId, string title, List<ContractBlock> contractBlocks);
        public void UpdateStatus(int contractId, ContractStatus status);
        public void AcceptContract(int contractId);
        public void RejectContract(int contractId);
        public void AcceptInvitation(int invitationId);
        public void RejectInvitation(int invitationId);
        public List<UserWithInvitation> GetInternalUsersWithInvitations(int contractId);
        public List<Approver> GetApproversByContractId(int contractId);
    }
}