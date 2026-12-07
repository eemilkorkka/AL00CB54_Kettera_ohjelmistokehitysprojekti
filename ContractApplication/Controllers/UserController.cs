using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;
using BCrypt.Net;
using System.Diagnostics;
using System.Windows;

namespace ContractApplication.Controllers
{
    internal class UserController
    {
        private UserRepository userRepository;

        public UserController()
        {
            userRepository = new UserRepository();
        }

        public Result CreateNewUser(string firstName, string lastName, string email, string username, string password, string role, string type)
        {
            try
            {
                if (userRepository.FindByUsername(username) != null && userRepository.FindByEmail(email) != null)
                    return new Result(false, "Tämä käyttäjä on jo olemassa.");

                if (email != string.Empty && !email.Contains("@"))
                    return new Result(false, "Virheellinen sähköpostiosoite.");

                if (password.Length < 12)
                    return new Result(false, "Salasanan tulee olla vähintään 12 merkkiä pitkä.");

                if (role == "Admin" && type == "External")
                    return new Result(false, "Admin ei voi olla tyyppiä External.");

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
                userRepository.Create(firstName, lastName, email, username, passwordHash, role, type);

                return new Result(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Result(false, "Käyttäjätiliä ei pystytty luomaan.");
            }
        }

        public Result GetAllUsers()
        {
            try
            {
                var users = userRepository.GetAll();
                return new Result<List<User>>(users, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Result(false, "Tapahtui virhe käyttäjiä hakiessa.");
            }
        }

        public Result GetAllInternalUsers()
        {
            try
            {
                var users = userRepository.GetAllInternalUsers();
                return new Result<List<User>>(users, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Result(false, "Tapahtui virhe sisäisiä käyttäjiä hakiessa.");
            }
        }

        public Result GetUserByEmail(string email)
        {
            try
            {
                var user = userRepository.FindByEmail(email);

                if (user == null)
                    return new Result(false, "Käyttäjää ei löytynyt.");

                return new Result<User>(user, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Result(false, "Tapahtui virhe käyttäjää hakiessa.");
            }
        }
    }
}
