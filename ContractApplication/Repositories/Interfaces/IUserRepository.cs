using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Repositories.Interfaces
{
    interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User FindByUsername(string username);
        User FindById(int id);
        void Create(User user);
    }
}
