using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;

namespace ContractApplication.Repositories.Interfaces
{
    interface ICommentRepository
    {
        public List<Comment> GetAllByListingId(int id);
        public void AddComment(string content, int userId, int contractId, int? contractBlockId);
    }
}
