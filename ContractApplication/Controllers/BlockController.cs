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

        public Result GetAllBlocks()
        {
            try
            {
                var blocks = contractBlockRepo.GetAll();
                return new Result<List<Block>>(blocks, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe palikoita hakiessa.");
            }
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

        public Result CopyBlock(string title, string body, int categoryId, int originalBlockId)
        {
            try
            {
                contractBlockRepo.Copy(title, body, categoryId, originalBlockId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe uutta sopimuspalikkaa luodessa.");
            }
        }

        public Result EditBlock(int id, string title, string body, int categoryId)
        {
            try
            {
                contractBlockRepo.Update(id, title, body, categoryId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe palikkaa muokattaessa.");
            }
        }

        public Result GetBlockById(int blockId)
        {
            try
            {
                var block = contractBlockRepo.FindById(blockId);

                if (block == null)
                    return new Result(false, "Palikkaa ei löytynyt.");

                return new Result<Block>(block, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe palikan hakemisessa.");
            }
        }
    }
}
