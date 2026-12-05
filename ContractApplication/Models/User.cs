using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public enum Role
    {
        Admin,
        Member,
        Stakeholder
    }

    public enum UserType
    {
        Internal,
        External
    }

    public class User
    {

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; } 
        public string Username { get; set; }
        public string? PasswordHash { get; set; }
        public Role Role { get; set; }
        public UserType Type { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public User() { }

        public User(int id, string firstName, string lastName, string email, string username, string passwordHash, Role role, UserType type)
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

    public class UserWithInvitation : User
    {
        public bool IsReviewer { get; set; }
        public bool IsApprover { get; set; }
    }
}
