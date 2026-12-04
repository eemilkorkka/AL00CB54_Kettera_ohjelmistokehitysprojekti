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
    class BlockRepository : IBlockRepository
    {
        public List<Block> GetAll()
        {
            return Database.Instance.Query("block as b")
                .Select("b.*", "c.name as categoryName")
                .SelectRaw("COUNT(cb.id) as contractCount")
                .LeftJoin("contract_block as cb", "b.id", "cb.sourceBlockId")
                .LeftJoin("contract_block_category as c", "b.categoryId", "c.id")
                .GroupBy("b.id")
                .Get<Block>()
                .ToList();
        }

        public Block? FindById(int id)
        {
            return Database.Instance.Query("block as b")
                .Select("b.*", "c.name as categoryName")
                .SelectRaw("COUNT(cb.id) as contractCount")
                .LeftJoin("contract_block as cb", "b.id", "cb.sourceBlockId")
                .LeftJoin("contract_block_category as c", "b.categoryId", "c.id")
                .Where("b.id", id)
                .GroupBy("b.id")
                .FirstOrDefault<Block>();
        }

        public void Create(string title, string body, int categoryId)
        {
            Database.Instance.Query("block").Insert(new
            {
                title,
                body,
                categoryId
            });
        }

        public void Update(int id, string title, string body, int categoryId)
        {
            Database.Instance.Query("block").Where("id", id).Update(new
            {
                title,
                body,
                categoryId,
                updatedAt = DateTime.Now
            });
        }

        public void Copy(string title, string body, int categoryId, int originalBlockId)
        {
            var existingBlock = Database.Instance.Query("block")
                .Where("id", originalBlockId)
                .Get<Block>()
                .FirstOrDefault();

            if (existingBlock == null)
                throw new InvalidOperationException(
                    $"Block with ID {originalBlockId} was not found.");

            Database.Instance.Query("block").Insert(new
            {
                title,
                body,
                categoryId,
                originalBlockId
            });
        }
    }
}
