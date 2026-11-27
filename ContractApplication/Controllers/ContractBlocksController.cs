using ContractApplication.Models;
using ContractApplication.Repositories;
using ContractApplication.Repositories.Interfaces;
using ContractApplication.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    public class ContractBlocksController
    {
        private readonly IContractBlocksRepository _blockRepository;
        private readonly ICategoryRepository _categoryRepository;

        private List<ContractBlock> _allBlocks = new List<ContractBlock>();

        public List<ContractBlock> Blocks { get; private set; } = new List<ContractBlock>();
        public List<Category> Categories { get; private set; } = new List<Category>();


        public ContractBlocksController()
        {
            _blockRepository = new ContractBlocksRepository();
            _categoryRepository = new CategoryRepository();


        }



        public void Load()
        {
            _allBlocks = _blockRepository.GetAll();
            Categories = _categoryRepository.GetAll();
            Blocks = _allBlocks.ToList();
        }

        public void FilterByCategoryId(int category_id)
        {
            Blocks = _allBlocks.Where(b => b.Category_id == category_id).ToList();
        }

        public void All()
        {
            Blocks = _allBlocks.ToList();
        }

    }
}
