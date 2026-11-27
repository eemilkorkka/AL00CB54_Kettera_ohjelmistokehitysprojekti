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
        void Create(string title, string body, int categoryId);
        void Copy(int originalBlockId);
    }
}
