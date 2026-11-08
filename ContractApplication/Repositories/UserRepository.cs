using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using MySqlConnector;
using SqlKata.Execution;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static ContractApplication.Models.User;

namespace ContractApplication.Repositories
{
    class UserRepository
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
            try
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
            var row = Database.Instance.Query("users")
            .Where("username", username)
            .FirstOrDefault();

            if (row == null)
                return null;

            return new User(
                row.id,
                row.firstName,
                row.lastName,
                row.email,                               
                row.username,
                row.password,
                Enum.Parse<RoleEnum>(row.role),
                Enum.Parse<UserType>(row.type)
            );
        }

        public User FindByEmail(string email)
        {
            var row = Database.Instance.Query("users")
            .Where("email", email)
            .FirstOrDefault();

            if (row == null)
                return null;

            return new User(
                row.id,
                row.firstName,
                row.lastName,
                row.email,
                row.username,
                row.password,
                Enum.Parse<RoleEnum>(row.role),
                Enum.Parse<UserType>(row.type)
            );
        }

        public List<User> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
