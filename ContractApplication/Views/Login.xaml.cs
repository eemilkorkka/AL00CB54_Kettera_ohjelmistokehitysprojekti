using ContractApplication.Controllers;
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


namespace ContractApplication
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private AuthController authController;
        private ContractRepository contractRepository;

        public LoginWindow()
        {
            InitializeComponent();

            authController = new AuthController();
            contractRepository = new ContractRepository();
            var contract = contractRepository.FindById(1);
        }

        private void loginButton_Click(object sender, RoutedEventArgs e)
        {
            var result = authController.Login(username.Text, password.Password);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            this.Close();
        }
    }
}
