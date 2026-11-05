using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public class User
    {
        public enum RoleEnum
        {
            admin,
            member,
            stakeholder
        };

        public enum UserType
        {
            Internal,
            External
        }

        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public RoleEnum Role { get; set; }
        public UserType Type { get; set; }

        public User(int id, string username, string passwordHash, RoleEnum role, UserType type)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
            Type = type;
        }
    }
}
