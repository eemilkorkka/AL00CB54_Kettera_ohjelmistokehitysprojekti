using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    internal class BlockController
    {
        private BlockRepository contractBlockRepo;

        public BlockController()
        {
            contractBlockRepo = new BlockRepository();
        }

        public Result CreateNewBlock(string title, string body, int categoryId)
        {
            try
            {
                contractBlockRepo.Create(title, body, categoryId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe uutta sopimuspalikkaa luodessa.");
            }
        }
    }
}
