using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Repositories;
using ContractApplication.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ContractApplication.Models;


namespace ContractApplication
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private AuthController authController;

        public LoginWindow()
        {
            InitializeComponent();

            authController = new AuthController();
        }

        private void loginButton_Click(object sender, RoutedEventArgs e)
        {
            var result = authController.Login(username.Text, password.Password);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Session.Type == UserType.External)
            {
                new Views.ExternalContractView().Show();
            }


            this.Close();
        }
    }
}
