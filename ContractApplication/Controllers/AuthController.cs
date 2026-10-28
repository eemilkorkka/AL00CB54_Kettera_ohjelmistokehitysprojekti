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
        UserRepository userRepository;

        public AuthController()
        {
            userRepository = new UserRepository();
        }

        public void Login(string username, string password)
        {
            User user = userRepository.FindByUsername(username);

            if (user == null)
            {
                MessageBox.Show("Virheelliset käyttäjätiedot!", "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                MessageBox.Show("Virheelliset käyttäjätiedot!", "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Kirjautuminen onnistui!");

            // Luo sessio, ohjaa käyttäjä kotisivulle.
        }

        public void Logout()
        {
            throw new NotImplementedException();
        }
    }
}
