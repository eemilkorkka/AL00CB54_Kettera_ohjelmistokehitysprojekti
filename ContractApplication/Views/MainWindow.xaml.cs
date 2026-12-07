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
using System.Windows.Navigation;
using System.Windows.Input;
namespace ContractApplication
{
    public partial class MainWindow : Window
    {
        public List<Contract> Contracts { get; private set; }
        private readonly ContractController contractController;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            contractController= new ContractController();

            var result = contractController.GetAllContracts();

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
    }
}