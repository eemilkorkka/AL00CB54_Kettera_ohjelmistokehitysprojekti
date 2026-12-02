using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication
{
    public class Session
    {
        // Sisäänkirjautuneen käyttäjän oleelliset tiedot

        public static int? UserId { get; private set; }
        public static string? FirstName { get; private set; }
        public static string? LastName { get; private set; }
        public static string? Email { get; private set; }
        public static string? Username { get; private set; }
        public static Role? Role { get; private set; }
        public static UserType? Type { get; private set; }

        public static string Display()
        {
            if (UserId == null)
                return "Et ole kirjautunut";

            return $"{FirstName} {LastName} ● {(Type == UserType.External ? "Ulkoinen käyttäjä" : "Sisäinen käyttäjä")}";
        }

        public static void Initialize(User user)
        {
            UserId = user.Id;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            Username = user.Username;
            Role = user.Role;
            Type = user.Type;
        }
    }
}