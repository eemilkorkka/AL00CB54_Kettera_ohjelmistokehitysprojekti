using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        public DateTime UpdatedAt { get; set; }
        #endregion

        public string CategoryName { get; set; }
        public int ContractCount { get; set; }
        public string Display => $"{ContractCount} sopimuksessa";

        public Block() { }

        public Block(int id, int categoryId, string title, string body, DateTime createdAt, DateTime updatedAt, string categoryName, int contractCount, int? originalBlockId = null)
        {
            Id = id;
            CategoryId = categoryId;
            OriginalBlockId = originalBlockId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            CategoryName = categoryName;
            ContractCount = contractCount;
        }
    }
}
