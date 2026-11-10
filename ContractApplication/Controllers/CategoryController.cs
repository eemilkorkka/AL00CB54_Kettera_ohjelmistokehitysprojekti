using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ContractApplication.Controllers
{
    internal class CategoryController
    {
        private CategoryRepository categoryRepo;

        public CategoryController()
        {
            categoryRepo = new CategoryRepository();
        }

        public Result CreateNewCategory(string name)
        {
            try
            {
                var category = categoryRepo.Create(name);
                return new Result<Category>(category, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe uutta kategoriaa luodessa.");
            }
        }

        public Result GetAllCategoriesWithBlockCount()
        {
            try
            {
                var categories = categoryRepo.GetAll();
                return new Result<List<Category>>(categories, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe kategorioita hakiessa!");
            }
        }
    }
}
