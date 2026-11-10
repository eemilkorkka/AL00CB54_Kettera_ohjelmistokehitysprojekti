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
        List<User> GetAll();
        User? FindByUsername(string username);
        User? FindByEmail(string email);
        User? FindById(int id);
        void Create(string firstName, string lastName, string email, string username, string passwordHash, string role, string type);
    }
}
