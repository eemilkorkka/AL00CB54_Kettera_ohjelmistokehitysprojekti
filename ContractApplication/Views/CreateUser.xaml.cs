using ContractApplication.Controllers;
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

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for CreateUser.xaml
    /// </summary>
    public partial class CreateUser : Window
    {
        private UserController userController;

        public CreateUser()
        {
            InitializeComponent();
            loggedInUserInfo.Content = Session.Display();

            userController = new UserController();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var result = userController.CreateNewUser(
                firstName.Text,
                lastName.Text,
                email.Text,
                username.Text,
                password.Password,
               ((ComboBoxItem)role.SelectedItem).Content.ToString(),
               ((ComboBoxItem)type.SelectedItem).Content.ToString()
            );

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show("Käyttäjä luotu onnistuneesti. Voit poistua", "Onnistui", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
        }
    }
}
