using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ContractApplication.Repositories
{
    class ContractBlocksRepository : IContractBlocksRepository
    {

        public List<ContractBlock> GetAll()
        {
            var result = new List<ContractBlock>();

            using (MySqlDataReader reader = Database.GetDatabase().SelectAll("contract_block"))
            {
                while (reader.Read())
                {
                    ContractBlock block = new ContractBlock();
                    block.Id = reader.GetInt32("id");
                    block.Contract_id = reader.GetInt32("contract_id");
                    block.Category_id = reader.GetInt32("category_id");
                    block.Title = reader.GetString("title");
                    block.Body = reader.GetString("body");
                    block.created_at = reader.GetDateTime("created_at");
                    // Tee tänne juttuja
                    // Title pitää saada tekstinä title repositorun avulla myöhemmin

                    result.Add(block);
                }
            }
            return result;



        }

    }
}
