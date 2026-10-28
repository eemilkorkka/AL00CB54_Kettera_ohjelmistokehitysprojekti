using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ContractApplication.Repositories
{
    class UserRepository : IUserRepository
    {
        private Database database;

        public UserRepository()
        {
            database = new Database();
        }

        public void Create(User user)
        {
            throw new NotImplementedException();
        }

        public User FindById(int id)
        {
            throw new NotImplementedException();
        }

        public User FindByUsername(string username)
        {
            MySqlDataReader reader = database.SelectWhere(new string[] { "*" }, "users", new List<WhereCondition> {
                new WhereCondition("username", "=", username)
            });

            try
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string _username = reader.GetString(1);
                    string passwordHash = reader.GetString(2);
                    Enum.TryParse(reader.GetString(3), out User.RoleEnum role);
                    Enum.TryParse(reader.GetString(4), out User.UserType type);

                    return new User(id, _username, passwordHash, role, type);
                }
            } finally 
            {
                reader?.Dispose();
            }

            return null;
        }

        public IEnumerable<User> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
