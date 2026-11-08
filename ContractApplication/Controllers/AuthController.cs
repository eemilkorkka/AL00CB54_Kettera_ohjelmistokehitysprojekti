using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ContractApplication.Models;
using ContractApplication.Repositories;

namespace ContractApplication.Controllers
{
    internal class AuthController
    {
        private UserRepository userRepository;

        public AuthController()
        {
            userRepository = new UserRepository();
        }

        //public Result Login(string username, string password)
        //{
        //    User user = userRepository.FindByUsername(username);

        //    if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        //    {
        //        return new Result(false, "Virheelliset käyttäjätiedot!");
        //    }

        //    // Luo sessio, ohjaa käyttäjä kotisivulle.

        //    Session.Initialize(user);
        //    MainWindow mainWindow = new MainWindow();
        //    mainWindow.Show();

        //    return new Result(true);
        //}

        public void Logout()
        {
            throw new NotImplementedException();
        }
    }
}
