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

            string[] columns = new string[] { "contractId", "position", "sourceBlockId", "title", "body" };

            var rows = contractBlocks.Select((b, i) => new object[]
            {
                contractId,
                i,                  
                b.SourceBlockId,    
                b.Title,
                b.Body
            });

            Database.Instance.Query("contract_block").Insert(columns, rows);
        }

        public Contract? FindById(int id)
        {
            throw new NotImplementedException();
            //var comments = commentRepo.GetAllByListingId(id);
            //var contract = Database.Instance.Query("contract")
            //    .Select("id", "title", "body", "userId", "status", "createdAt")
            //    .Where("id", id).FirstOrDefault<Contract>();

            //return new Contract(
            //    contract.Id,
            //    contract.Title,
            //    contract.Body,
            //    contract.UserId,
            //    contract.Status,
            //    comments,
            //    contract.CreatedAt
            //);
        }

    }
}
