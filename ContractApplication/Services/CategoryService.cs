using ContractApplication.Controllers;
using ContractApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ContractApplication.Services
{
    public class CategoryService
    {
        private CategoryController categoryController;

        public CategoryService()
        {
            categoryController = new CategoryController();
        }

        public List<Category> LoadCategories()
        {
            var result = categoryController.GetAllCategoriesWithBlockCount();

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return new List<Category>();
            }

            if (result is Result<List<Category>> categoriesData && categoriesData.Data != null)
            {
                return categoriesData.Data;
            }

            return new List<Category>();
        }
    }
}
