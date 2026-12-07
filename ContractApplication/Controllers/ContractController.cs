using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    internal class ContractController
    {
        private readonly ContractRepository _ContractRepository;


        public ContractController()
        {
            _ContractRepository = new ContractRepository();
        }

        public Contract? LoadContract(int ContractId)
        {
            // Jos pitää kattoo että onko käyttäjällä käyttöoikeudet
            return _ContractRepository.GetContract(ContractId);
        }


    }
}
