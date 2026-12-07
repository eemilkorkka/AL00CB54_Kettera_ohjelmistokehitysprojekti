using ContractApplication.Models;
using ContractApplication.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace ContractApplication
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var lista = new List<Contract>
            {
                new Contract { Id = 1, Title = "Vuokrasopimus — Koivukatu 12 A 4",
                                Status = ContractStatus.Draft, CreatedAt = new DateTime(2026, 11, 3) },

                new Contract { Id = 2, Title = "Liikehuoneisto — Kauppakatu 3",
                                Status = ContractStatus.InReview, CreatedAt = new DateTime(2026, 11, 2) }
            };

            contractList.ItemsSource = lista;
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