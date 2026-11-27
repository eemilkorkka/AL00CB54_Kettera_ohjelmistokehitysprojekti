using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Categories.xaml
    /// </summary>

    public partial class Categories : Window
    {
        public ObservableCollection<Category> CategoryItems { get; }
        private CategoryRepository categoryRepo;
        private CategoryController categoryController;

        public Categories()
        {
            InitializeComponent();
            DataContext = this;
            
            CategoryItems = new ObservableCollection<Category>();
            categoryController = new CategoryController();
            
            PopulateCategoriesCollection();
        }

        private void PopulateCategoriesCollection()
        {
            var result = categoryController.GetAllCategoriesWithBlockCount();

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result != null && result is Result<List<Category>> resultWithData)
            {
                foreach (var category in resultWithData.Data)
                {
                    category.CreatedAt = category.CreatedAt.Date;
                    CategoryItems.Add(category);
                }
            }
        }

        private void CreateCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            var result = categoryController.CreateNewCategory(newCategory.Text);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<Category> resultWithData)
            {
                var category = resultWithData.Data;
                if (category == null) return;

                CategoryItems.Add(category);
            }
        }

        private void DeleteCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Category category = (Category)button.DataContext;

            var result = categoryController.DeleteCategory(category.Id);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CategoryItems.Remove(category);
        }

        private void RenameCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Category category = (Category)button.DataContext;
            RenameCategory renameCategoryWindow = new RenameCategory(category.Id);

            renameCategoryWindow.ShowDialog();

            CategoryItems.Clear();
            PopulateCategoriesCollection();
        }
    }
}
