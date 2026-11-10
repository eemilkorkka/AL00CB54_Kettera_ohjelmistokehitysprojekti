using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using ContractApplication.Models;
using ContractApplication.Repositories;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Categories.xaml
    /// </summary>

    public partial class Categories : Window
    {
        public ObservableCollection<Category> CategoryItems { get; }
        private CategoryRepository categoryRepo;

        public Categories()
        {
            InitializeComponent();
            DataContext = this;
            
            CategoryItems = new ObservableCollection<Category>();
            categoryRepo = new CategoryRepository();
            
            PopulateCategoriesCollection();
        }

        private void PopulateCategoriesCollection()
        {
            try
            {
                var categories = categoryRepo.GetAll();

                if (categories != null)
                {
                    foreach (var category in categories)
                    {
                        category.CreatedAt = category.CreatedAt.Date;
                        CategoryItems.Add(category);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                MessageBox.Show("Tapahtui virhe kategorioita hakiessa!", "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
