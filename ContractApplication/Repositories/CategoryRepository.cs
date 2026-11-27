using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using ContractApplication.Views;
using MySqlConnector;
using SqlKata.Execution;
using System.Windows;
using System.Xml.Linq;

namespace ContractApplication.Repositories
{
    class CategoryRepository : ICategoryRepository
    {
        public Category Create(string name)
        {
            int id = Database.Instance.Query("contract_block_category").InsertGetId<int>(new
            {
                name
            });

            return Database.Instance.Query("contract_block_category")
                .Select("id", "name", "created_at as CreatedAt")
                .Where("id", id)
                .FirstOrDefault<Category>();
        }

        public void Delete(int id)
        {
            Database.Instance.Query("contract_block_category").Where("id", id).Delete();
        }

        public Category? FindById(int id)
        {
            return Database.Instance.Query("contract_block_category as c")
                .Select("c.id", "c.name", "c.created_at as CreatedAt")
                .SelectRaw("COUNT(b.id) AS blockCount")
                .LeftJoin("contract_block as b", "b.category_id", "c.id")
                .Where("c.id", id)
                .GroupBy("c.id")
                .FirstOrDefault<Category>();
        }

        public Category? FindByName(string username)
        {
            throw new NotImplementedException();
        }

        public List<Category> GetAll()
        {
            var categories = Database.Instance.Query("contract_block_category as c")
                .Select("c.id", "c.name", "c.created_at as CreatedAt")
                .SelectRaw("COUNT(b.id) AS blockCount")
                .LeftJoin("contract_block as b", "b.category_id", "c.id")
                .GroupBy("c.id")
                .Get<Category>()
                .ToList();

            return categories;
        }

        public void Update(int id, string newName)
        {
            Database.Instance.Query("contract_block_category").Where("id", id).Update(new
            {
                name = newName
            });
        }
    }
}
