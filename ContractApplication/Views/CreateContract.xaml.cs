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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for CreateContract.xaml
    /// </summary>
    public partial class CreateContract : Page
    {
        public CreateContract()
        {
            InitializeComponent();
        }

        private void Preview_Click(object sender, RoutedEventArgs e)
        {

        }

        private void InviteReviewers_Click(object sender, RoutedEventArgs e)
        {

        }

        private void NewBlock_Click(object sender, RoutedEventArgs e)
        {
            var ikkuna = new BlockCreation();
            ikkuna.ShowDialog();

        }

        private void SaveDraft_Click(object sender, RoutedEventArgs e)
        {

        }


        private void AddBlock_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MoveUp_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MoveDown_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EditPart_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemovePart_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
