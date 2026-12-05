using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BlockCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Display => $"{Name} ({BlockCount})";


        public Category() { }

        public Category(int id, string name, int blockCount, DateTime createdAt)
        {
            Id = id;
            Name = name;
            BlockCount = blockCount;
            CreatedAt = createdAt;
        }
    }
}
