using System;
using System.Text;
using System.Collections.Generic;
using System.Windows;
using ContractApplication.Models;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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
                               Updated = new DateTime(2026, 11, 2) },

                new Contract { Id = 3, Title = "Autopaikka — Koivukatu 12 P8",
                               Customer = "Jari Nieminen", Status = "Odottaa vuokralaista",
                               Updated = new DateTime(2026, 10, 20) }
            };

            contractList.ItemsSource = lista;
        }

        private void newContractButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Uusi sopimus -näkymä tulee tähän.");

        }
    }
}