using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public class Block
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public int? OriginalBlockId { get; set; }
        public required string Title { get; set; }
        public required string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        public Block() { }

        public Block(int id, int categoryId, string title, string body, DateTime createdAt, int? originalBlockId = null)
        {
            Id = id;
            CategoryId = categoryId;
            OriginalBlockId = originalBlockId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
        }
    }
}
