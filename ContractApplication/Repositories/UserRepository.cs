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

        public void Create(string firstName, string lastName, string email, string username, string passwordHash, string role, string type)
        {
            try
            {
                string[] fields = { "firstName", "lastName", "email", "username", "password", "role", "type" };
                object[] values = { firstName, lastName, email, username, passwordHash, role, type };
                database.Insert("users", fields, values);
            } catch (Exception ex) 
            {
                throw;
            }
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
                    string firstName = reader.GetString(1);
                    string lastName = reader.GetString(2);
                    string email = reader.IsDBNull(3) ? "" : reader.GetString(3); 
                    string _username = reader.GetString(4);
                    string passwordHash = reader.GetString(5);
                    Enum.TryParse(reader.GetString(6), out User.RoleEnum role);
                    Enum.TryParse(reader.GetString(7), out User.UserType type);

                    return new User(id, firstName, lastName, email, _username, passwordHash, role, type);
                }
            } finally 
            {
                reader?.Dispose();
            }

            return null;
        }

        public User FindByEmail(string email)
        {
            MySqlDataReader reader = database.SelectWhere(new string[] { "*" }, "users", new List<WhereCondition> {
                new WhereCondition("email", "=", email)
            });

            try
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string firstName = reader.GetString(1);
                    string lastName = reader.GetString(2);
                    string _email = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    string _username = reader.GetString(4);
                    string passwordHash = reader.GetString(5);
                    Enum.TryParse(reader.GetString(6), out User.RoleEnum role);
                    Enum.TryParse(reader.GetString(7), out User.UserType type);

                    return new User(id, firstName, lastName, _email, _username, passwordHash, role, type);
                }
            }
            finally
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
