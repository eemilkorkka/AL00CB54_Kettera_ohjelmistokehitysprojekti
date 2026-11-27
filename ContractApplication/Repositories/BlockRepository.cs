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
        public Block? FindById(int id)
        {
            return Database.Instance.Query("block")
                .Select("id", "title", "body", "categoryId", "createdAt", "originalBlockId")
                .Where("id", id)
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
                categoryId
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
