using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{
    interface ICategoryRepository
    {
        List<Category> GetAll();
        Category? FindByName(string username);
        Category? FindById(int id);
        Category Create(string name);
        void Delete(int id);
        void Update(int id, string newName);
    }
}
