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
            Admin,
            Member,
            Stakeholder
        };

        public enum UserType
        {
            Internal,
            External
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; } 
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public RoleEnum Role { get; set; }
        public UserType Type { get; set; }

        public User() { }

        public User(int id, string firstName, string lastName, string email, string username, string passwordHash, RoleEnum role, UserType type)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
            Type = type;
        }
    }
}
