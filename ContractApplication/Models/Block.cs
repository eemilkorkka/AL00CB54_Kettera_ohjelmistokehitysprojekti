using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public class Block
    {
        #region Block taulun rivit
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int? OriginalBlockId { get; set; }
        public required string Title { get; set; }
        public required string Body { get; set; }
        public DateTime CreatedAt { get; set; }
        #endregion

        public string CategoryName { get; set; }

        public Block() { }

        public Block(int id, int categoryId, string title, string body, DateTime createdAt, string categoryName, int? originalBlockId = null)
        {
            Id = id;
            CategoryId = categoryId;
            OriginalBlockId = originalBlockId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
            CategoryName = categoryName;
        }
    }
}
