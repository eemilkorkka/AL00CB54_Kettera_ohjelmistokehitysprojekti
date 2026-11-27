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
        public void Copy()
        {
            throw new NotImplementedException();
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

        public void Copy(int originalBlockId)
        {
            throw new NotImplementedException();
        }
    }
}
