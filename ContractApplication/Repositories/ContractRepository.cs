﻿using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using SqlKata;
using SqlKata.Execution;


namespace ContractApplication.Repositories.Interfaces
{
    class ContractRepository : IContractRepository
    {
        public Contract? FindById(int id)
        {
            var contract = Database.Instance.Query("contract")
                .Where("id", id)
                .FirstOrDefault<Contract>();

            if (contract == null)
                return null;

            var contractBlocks = Database.Instance.Query("contract_block")
                .Where("contractId", contract.Id)
                .Get<ContractBlock>();

            return new Contract(
                contract.Id,
                contract.Title,
                contract.UserId,
                contract.Status,
                contractBlocks.ToList(),
                contract.CreatedAt,
                contract.UpdatedAt
            );
        }

        public Contract Create(string title, int userId, List<ContractBlock> contractBlocks)
        {
            var now = DateTime.Now;

            int contractId = Database.Instance.Query("contract").InsertGetId<int>(new
            {
                title,
                userId,
                updatedAt = now
            });

            if (contractBlocks.Count > 0)
            {
                string[] columns = { "contractId", "position", "sourceBlockId", "title", "body", "updatedAt" };

                var rows = contractBlocks.Select((b, i) => new object[]
                {
                    contractId,
                    i,
                    b.SourceBlockId,
                    b.Title,
                    b.Body,
                    now
                });

                Database.Instance.Query("contract_block").Insert(columns, rows);
            }

            var contract = Database.Instance.Query("contract")
                .Where("id", contractId)
                .First<Contract>();

            contract.Blocks = Database.Instance.Query("contract_block")
                .Where("contractId", contractId)
                .OrderBy("position")
                .Get<ContractBlock>()
                .ToList();

            return contract;
        }

        public void Update(int contractId, string title, List<ContractBlock> contractBlocks)
        {
            var now = DateTime.Now;

            Database.Instance.Query("contract").Where("id", contractId).Update(new
            {
                title,
                updatedAt = now
            });

            Database.Instance.Query("contract_block").Where("contractId", contractId).Delete();

            if (contractBlocks.Count == 0) return;

            string[] columns = { "contractId", "position", "sourceBlockId", "title", "body", "updatedAt" };

            var rows = contractBlocks.Select((b, i) => new object[]
            {
                contractId,
                i,
                b.SourceBlockId,
                b.Title,
                b.Body,
                now
            });

            Database.Instance.Query("contract_block").Insert(columns, rows);
        }

        public void UpdateStatus(int contractId, ContractStatus contractStatus)
        {
            Database.Instance.Query("contract").Where("id", contractId).Update(new
            {
                status = contractStatus.ToString()
            });
        }

        public void InviteReviewers(int contractId, List<ContractInvitation> invitations)
        {
            if (invitations == null || invitations.Count == 0)
                return;

            string[] columns = new string[] { "contractId", "userId", "isReviewer", "isApprover", "isRenter", "status", "approval", "createdAt" };

            var rows = invitations.Select(i => new object[]
            {
                i.ContractId,
                i.UserId,
                i.IsReviewer,
                i.IsApprover,
                i.IsRenter,
                i.Status.ToString(),
                i.Approval.ToString(),
                i.CreatedAt
            });

            Database.Instance.Query("contract_invitations").Insert(columns, rows);
        }

        public List<UserWithInvitation> GetInternalUsersWithInvitations(int contractId)
        {
            var users = Database.Instance.Query("users as u")
                .Select("u.*")
                .SelectRaw("COALESCE(ci.isReviewer, 0) as IsReviewer")
                .SelectRaw("COALESCE(ci.isApprover, 0) as IsApprover")
                .LeftJoin("contract_invitations as ci", j => j
                    .On("u.id", "ci.userId")
                    .Where("ci.contractId", contractId))
                .Where("u.type", UserType.Internal.ToString())
                .Get<UserWithInvitation>()
                .ToList();

            return users;
        }

        public List<Approver> GetApproversByContractId(int contractId)
        {
            return Database.Instance.Query("users as u")
                .Select("u.*")
                .Select("ci.approval as ApprovalStatus", "ci.approvalDecidedAt as ApprovedAt")
                .Join("contract_invitations as ci", "u.id", "ci.userId")
                .Where("ci.contractId", contractId)
                .Where("ci.isApprover", true)
                .Get<Approver>()
                .ToList();
        }

        public List<Contract> GetAll()
        {
            return Database.Instance.Query("contract as c")
             .LeftJoin("contract_invitations as ci", join => join
                 .On("ci.contractId", "c.id")
                 .Where("ci.isRenter", 1))
             .LeftJoin("users as u", "u.id", "ci.userId")
             .Select("c.*")
             .SelectRaw("GROUP_CONCAT(CONCAT(u.firstName, ' ', u.lastName) SEPARATOR ', ') AS renter")
             .GroupBy("c.id")
             .Get<Contract>()
             .ToList();
        }

        public void AcceptContract(int contractId)
        {
            Database.Instance.Query("contract_invitations")
                .Where("contractId", contractId)
                .Where("userId", Session.UserId)
                .Update(new
                {
                    approval = ApprovalStatus.Approved.ToString(),
                    approvalDecidedAt = DateTime.Now
                });
        }

        public void RejectContract(int contractId)
        {
            Database.Instance.Query("contract_invitations")
                .Where("contractId", contractId)
                .Where("userId", Session.UserId)
                .Update(new
                {
                    approval = ApprovalStatus.Rejected.ToString(),
                    approvalDecidedAt = DateTime.Now
                });
        }

        public List<Contract> GetRentersContracts(int renterId)
        {
            return Database.Instance.Query("contract as c")
                .Join("contract_invitations as ci", join => join
                    .On("ci.contractId", "c.id")
                    .Where("ci.isRenter", 1))
                .LeftJoin("users as u", "u.id", "ci.userId")
                .Where("ci.userId", renterId)
                .Select("c.*")
                .SelectRaw("GROUP_CONCAT(CONCAT_WS(' ', u.firstName, u.lastName) SEPARATOR ', ') AS renter")
                .GroupBy("c.id")
                .Get<Contract>()
                .ToList();
        }

        public List<ContractInvitation> GetInvitationsByUserId(int userId)
        {
            return Database.Instance.Query("contract_invitations as ci")
                .Select("ci.*", "c.title as contractTitle")
                .Join("contract as c", "ci.contractId", "c.id")
                .Where("ci.userId", userId)
                .Where("ci.status", "pending")
                .Get<ContractInvitation>()
                .ToList();
        }

        public void AcceptInvitation(int invitationId)
        {
            Database.Instance.Query("contract_invitations as ci").Where(new
            {
                userId = Session.UserId,
                id = invitationId,
            }).Update(new
            {
                status = InvitationStatus.Accepted.ToString()
            });
        }

        public void RejectInvitation(int invitationId)
        {
            Database.Instance.Query("contract_invitations as ci").Where(new
            {
                userId = Session.UserId,
                id = invitationId
            }).Update(new
            {
                status = InvitationStatus.Rejected.ToString()
            });
        }
    }
}
