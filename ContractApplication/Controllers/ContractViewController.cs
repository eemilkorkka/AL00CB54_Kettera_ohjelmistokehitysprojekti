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
    internal class ContractViewController
    {
        // public Comment julkaise kommentti!! TODO:
        // public List<Comment> GetAllByListingId(int id);
        // public List<ContractView> GetContract(int contractId);


        private readonly ContractViewRepository _ContractViewRepository;
        private readonly CommentRepository _CommentRepository;

        private int ContractID; // PITÄÄ SAADA TÄLLE ARVO EDELLISESTÄ JA TUODA SE!!!
        private int UserID; // KIRJAUTUNEEN KÄYTTÄJÖN ID TÄHÄN

        public ContractViewController()
        {
            _ContractViewRepository = new ContractViewRepository();
            _CommentRepository = new CommentRepository();
        }

        public List<Comment> loadComment()
        {
            return _CommentRepository.GetAllByListingId(ContractID);
        }
        public List<ContractView> loadContract()
        {
            return _ContractViewRepository.GetContract(ContractID);
        }


        private List<Comment> _AllComments = new List<Comment>(); // Kaikki kommentit joko listaan mistä filtteri valitsee näytettävät kommentit (-> user auth)


        // Contract ID pitää saada edellisestä siirtymästä, että voi ladata sopimuksen täälä ja sopimukseen kuuluvat kommentit
        // Kommenttien lisääminen // Pitäis olla toimiva, mutta pitää muistaa aina LADATA kommentit uudestaan aina kun niitä julkaisee!!!!!!

        public void PostComment(string content)
        {
            _CommentRepository.AddComment(content, UserID, ContractID);
            loadComment();
        }
        public void Load()
        {
            loadContract();
            loadComment();

        }


    }
}
