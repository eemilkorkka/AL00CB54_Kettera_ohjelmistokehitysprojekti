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
    /// Interaction logic for RenameCategory.xaml
    /// </summary>
    public partial class RenameCategory : Window
    {
        private CategoryController categoryController;
        private int categoryId;

        public RenameCategory(int id)
        {
            InitializeComponent();
            categoryId = id;
            categoryController = new CategoryController();
        }

        private void Rename_Click(object sender, RoutedEventArgs e)
        {
            var result = categoryController.UpdateCategory(categoryId, categoryName.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
