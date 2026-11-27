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

        public Result DeleteCategory(int id)
        {
            try
            {
                var category = categoryRepo.FindById(id);

                if (category == null)
                    return new Result(false, "Kategoriaa ei löytynyt.");

                if (category.BlockCount > 0)
                    return new Result(false, "Kategoriassa on palikoita, joten sitä ei voi poistaa!");

                categoryRepo.Delete(id);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe kategoriaa poistaessa!");
            }
        }

        public Result UpdateCategory(int id, string newName)
        {
            try
            {
                var category = categoryRepo.FindById(id);

                if (category == null)
                    return new Result(false, "Kategoriaa ei löytynyt.");

                categoryRepo.Update(id, newName);
                return new Result(true);

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe kategorian uudelleen nimeämisessä!");
            }
        }
    }
}
