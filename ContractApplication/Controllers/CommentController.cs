using ContractApplication.Models;
using ContractApplication.Repositories;
using ContractApplication.Models;
using ContractApplication.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ContractApplication.Controllers
{
    internal class CommentController
    {
        private readonly CommentRepository commentRepository = new CommentRepository();

        public Result<List<Comment>> GetForContract(int contractId)
        {
            var comments = commentRepository.GetAllByListingId(contractId);

            // Ulkoinen käyttäjä näkee vain omat kommenttinsa
            if (Session.Type == UserType.External)
            {
                comments = comments.Where(c => c.UserId == Session.UserId).ToList();
            }

            return new Result<List<Comment>>(comments, true);
        }

        public Result Add(int contractId, string body, int? contractBlockId)
        {
            if (Session.UserId == null)
                return new Result(false, "Et ole kirjautunut sisään.");

            if (string.IsNullOrWhiteSpace(body))
                return new Result(false, "Kommentti ei voi olla tyhjä.");

            commentRepository.AddComment(body, Session.UserId.Value, contractId, contractBlockId);
            return new Result(true);
        }
    }
}