using ContractApplication.Models;
using ContractApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    internal class ContractViewController
    {
        // public Comment julkaise kommentti!! TODO:
        // public List<Comment> GetAllByListingId(int id);
        // public List<ContractView> GetContract(int contractId);


        private readonly ContractViewRepository _ContractViewRepository;
        private List<Comment> _AllComments = new List<Comment>();


        public ContractViewController()
        {
            _ContractViewRepository = new ContractViewRepository();
        }

        // Contract ID pitää saada edellisestä siirtymästä, että voi ladata sopimuksen täälä ja sopimukseen kuuluvat kommentit
        // Kaikki kommentit joko listaan mistä filtteri valitsee näytettävät kommentit (-> user auth)

        // Kommenttien lisääminen // Pitäis olla toimiva, mutta pitää muistaa aina LADATA kommentit uudestaan aina kun niitä julkaisee!!!!!!

    }
}
