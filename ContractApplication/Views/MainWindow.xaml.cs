using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Views;
using SqlKata;
using SqlKata.Compilers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using System.Windows.Input;
namespace ContractApplication
{
    public partial class MainWindow : Window
    {
        public List<Contract> Contracts { get; private set; } = new List<Contract>();
        private readonly ContractController contractController;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            contractController= new ContractController();

            var result = Session.Type == UserType.Internal ? contractController.GetAllContracts() : contractController.GetRentersContracts();

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Tapahtui virhe sopimuksia hakiessa.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<List<Contract>> contract && contract.Data != null)
            {
                Contracts = contract.Data;
            }
        }

        private void ContractList_ItemDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(contractList, e.OriginalSource as DependencyObject) as ListViewItem;

            if (item?.DataContext is Contract contract)
            {
                if (Session.UserId == contract.UserId)
                {
                    ContractManagement window = new ContractManagement(contract.Id);
                    window.Show();
                    this.Close();
                }
                else
                {
                    if (Session.Type == UserType.Internal)
                    {
                        ContractReview window = new ContractReview(contract.Id);
                        window.Show();
                        this.Close();
                    }
                    else
                    {
                        ExternalContractView window = new ExternalContractView(contract.Id);
                        window.Show();
                        this.Close();
                    }
                }
            }
        }

        private void newContractButton_Click(object sender, RoutedEventArgs e)
        {
            new ContractManagement().Show();
        }


        private void contractList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (contractList.SelectedItem is Contract valittu)
            {
                new ContractManagement(valittu.Id).Show();
            }
        }

        private void settingsButton_Click(object sender, RoutedEventArgs e)
        {
            new UserList().Show();
        }
    }
}