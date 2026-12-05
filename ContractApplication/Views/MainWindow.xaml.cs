using System;
using System.Text;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ContractApplication.Models;
using ContractApplication.Views;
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
                               Customer = "Anna Korhonen", Status = "Luonnos",
                               Updated = new DateTime(2026, 11, 3) },

                new Contract { Id = 2, Title = "Liikehuoneisto — Kauppakatu 3",
                               Customer = "Kahvila Puro Oy", Status = "Sisäisessä hyväksynnässä",
                               Updated = new DateTime(2026, 11, 2) }
            };

            contractList.ItemsSource = lista;
        }

        private void newContractButton_Click(object sender, RoutedEventArgs e)
        {
            var nav = new NavigationWindow
            {
                //Content = new CreateContract(),
                Width = 1280,
                Height = 800
            };
            nav.Show();

        }
    }
}