using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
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
        /*
            Repository luokka, joka sisältää varsinaiset CRUD operaatiot (CREATE, READ, UPDATE, DELETE) users taululle. Toimii ikään kuin Modelin ja Controllerin välissä.
            Tällöin itse Controllerin koodi pysyy siistinä, sillä sielä voidaan kutsua esim. Create() tai FindById() metodeja ilman, että tietokanta logiikkaa tarvitsisi
            kirjoittaa Controller luokkaan.
        
            Controlleri voi keskittyä käyttäjän antaman syötteen validointiin ja käyttäjän siirtämiseen ikkunasta toiseen, 
            esim. sisäänkirjautumisen jälkeen => ohjaa käyttäjä kotinäytölle.
        */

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

        public List<User> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
