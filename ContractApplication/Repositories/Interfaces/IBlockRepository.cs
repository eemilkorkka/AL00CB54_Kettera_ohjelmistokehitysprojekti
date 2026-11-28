using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{   
    interface IBlockRepository
    {
        List<Block> GetAll();
        public Block? FindById(int id);
        void Create(string title, string body, int categoryId);
        void Update(int id, string title, string body, int categoryId);
        void Copy(string title, string body, int categoryId, int originalBlockId);
    }
}
