using ContractApplication.Controllers;
using ContractApplication.Models;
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
    /// Interaction logic for ContractBlockCreation.xaml
    /// </summary>
    public partial class ContractBlockCreation : Window
    {
        public List<Category> Categories { get; set; }
        public int SelectedCategory { get; set; }
        private CategoryController categoryController;
        private ContractBlockController contractBlockController;

        // Tämä annetaan argumenttia kun palikanluonti ikkuna näytetään
        // esimerkki: ContractBlockCreation window = new ContractBlockCreation(contract.Id)
        // window.Show();
        private int contractId;

        public ContractBlockCreation()
        {
            categoryController = new CategoryController();
            contractBlockController = new ContractBlockController();
            Categories = new List<Category>();

            var result = categoryController.GetAllCategoriesWithBlockCount();

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<List<Category>> categoriesData)
            {
                if (categoriesData.Data == null)
                {
                    MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Categories = categoriesData.Data;
            }

            InitializeComponent();
            this.DataContext = this;
        }

        public void Save_Click(object sender, RoutedEventArgs e)
        {
            var result = contractBlockController.CreateNewContractBlock(1, blockName.Text, body.Text, SelectedCategory);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}
