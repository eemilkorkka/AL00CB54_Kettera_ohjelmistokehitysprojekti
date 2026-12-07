using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContractApplication.Models;
using ContractApplication.Repositories.Interfaces;
using SqlKata.Execution;

namespace ContractApplication.Repositories
{
    class CommentRepository : ICommentRepository
    {
        public List<Comment> GetAllByListingId(int contractId)
        {
            return Database.Instance.Query("comment as c")
                .Select(
                    "c.id",
                    "c.body",
                    "c.userId",
                    "c.contractId",
                    "c.contractBlockId",
                    "c.createdAt",
                    "u.type as AuthorType"
                )
                .SelectRaw("CONCAT(u.firstName, ' ', u.lastName) as AuthorName")
                .LeftJoin("users as u", "u.id", "c.userId")
                .Where("c.contractId", contractId)
                .Get<Comment>()
                .ToList();
        }

        public void AddComment(string content, int userId, int contractId, int? contractBlockId)
        {
            Database.Instance.Query("comment").Insert(new
            {
                body = content,
                userId,
                contractId,
                contractBlockId
            });
        }
    }
}
