using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using SqlKata.Execution;
using System.Reflection.Metadata.Ecma335;

namespace ContractApplication.Repositories
{
    class UserRepository : IUserRepository
    {
        /*
            Repository luokka, joka sisältää varsinaiset CRUD operaatiot (CREATE, READ, UPDATE, DELETE) users taululle. Toimii ikään kuin Modelin ja Controllerin välissä.
            Tällöin itse Controllerin koodi pysyy siistinä, sillä sielä voidaan kutsua esim. Create() tai FindById() metodeja ilman, että tietokanta logiikkaa tarvitsisi
            kirjoittaa Controller luokkaan.
        
            Controlleri voi keskittyä käyttäjän antaman syötteen validointiin ja käyttäjän siirtämiseen ikkunasta toiseen, 
            esim. sisäänkirjautumisen jälkeen => ohjaa käyttäjä kotinäytölle.
        */

        public void Create(string firstName, string lastName, string email, string username, string passwordHash, string role, string type)
        {
            Database.Instance.Query("users").Insert(new
            {
                firstName,
                lastName,
                email,
                username,
                password = passwordHash,
                role,
                type
            });
        }

        public User? FindById(int id)
        {
            var user = Database.Instance.Query("users")
                .Where("id", id)
                .FirstOrDefault<User>();

            return user;
        }

        public User? FindByUsername(string username)
        {
            var user = Database.Instance.Query("users")
                .Select("id", "firstName", "lastName", "email", "username", "password as PasswordHash", "role", "type")
                .Where("username", username)
                .FirstOrDefault<User>();

            return user;
        }

        public User? FindByEmail(string email)
        {
            var user = Database.Instance.Query("users")
                .Select("id", "firstName", "lastName", "email", "username", "password as PasswordHash", "role", "type")
                .Where("email", email)
                .FirstOrDefault<User>();

            return user;
        }

        public List<User> GetAllInternalUsers()
        {
            return Database.Instance.Query("users")
                .Where("type", UserType.Internal.ToString())
                .Get<User>()
                .ToList();
        }

        public List<User> GetAll()
        {
            return Database.Instance.Query("users").Get<User>().ToList();
        }
    }
}
