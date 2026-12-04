using ContractApplication.Models;
using SqlKata.Execution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{
    class ContractRepository : IContractRepository
    {
        private CommentRepository commentRepo = new CommentRepository();

        public void Create(string title, int userId, List<ContractBlock> contractBlocks)
        {
            int contractId = Database.Instance.Query("contract").InsertGetId<int>(new
            {
                title,
                userId
            });

            if (contractBlocks.Count == 0) return;

            string[] columns = new string[] { "contractId", "position", "sourceBlockId", "title", "body", "updatedAt" };

            var rows = contractBlocks.Select((b, i) => new object[]
            {
                contractId,
                i,                  
                b.SourceBlockId,    
                b.Title,
                b.Body,
                b.UpdatedAt
            });

            Database.Instance.Query("contract_block").Insert(columns, rows);
        }

        public void Update(int contractId, string title, List<ContractBlock> contractBlocks)
        {
            Database.Instance.Query("contract").Where("id", contractId).Update(new
            {
                title,
                updatedAt = DateTime.Now
            });

            // Poistetaan olemassa olevat sopimuspalikat
            Database.Instance.Query("contract_block").Where("contractId", contractId).Delete();

            if (contractBlocks.Count == 0) return;

            string[] columns = new string[] { "contractId", "position", "sourceBlockId", "title", "body", "updatedAt" };

            var rows = contractBlocks.Select((b, i) => new object[]
            {
                contractId,
                i,
                b.SourceBlockId,
                b.Title,
                b.Body,
                b.UpdatedAt
            });

            Database.Instance.Query("contract_block").Insert(columns, rows);
        }

        public Contract? FindById(int id)
        {
            //var comments = commentRepo.GetAllByListingId(id);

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

    }
}
