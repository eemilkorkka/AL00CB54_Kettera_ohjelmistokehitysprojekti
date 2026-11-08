//using ContractApplication.Models;
//using ContractApplication.Repositories.Interfaces;
//using MySqlConnector;

//namespace ContractApplication.Repositories
//{
//    class CategoryRepository : ICategoryRepository
//    {
//        public void Create(string name)
//        {
//            try
//            {
//                Database.GetDatabase().Insert("contract_block_category", new string[] { "name" }, new object[] { name });
//            }
//            catch
//            {
//                throw;
//            }
//        }

//        public void Delete(int id)
//        {
//            try
//            {
//                Database.GetDatabase().DeleteWhere("contract_block_category", new List<WhereCondition>
//                {
//                    new WhereCondition("id", "=", id)
//                });
//            }
//            catch
//            {
//                throw;
//            }
//        }

//        public Category FindById(int id)
//        {
//            throw new NotImplementedException();
//        }

//        public Category FindByName(string username)
//        {
//            throw new NotImplementedException();
//        }

//        public List<Category> GetAll()
//        {
//            List<Category> categories = new List<Category>();   
//            MySqlDataReader reader = Database.GetDatabase().SelectAll("contract_block_category");

//            try
//            {
//                while (reader.Read())
//                {
//                    int id = reader.GetInt32(0);
//                    string name = reader.GetString(1);
//                    DateTime createdAt = reader.GetDateTime(2);

//                    categories.Add(new Category(id, name, createdAt));
//                    reader.NextResult();
//                }
//            }
//            catch
//            {
//                throw;
//            }
//            finally
//            {
//                reader?.Dispose();
//            }

//            return categories;
//        }

//        public void Update(int id)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
