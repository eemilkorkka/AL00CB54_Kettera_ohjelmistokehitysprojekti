using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    internal class ContractView
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public int UserId { get; set; }
        public int Status { get; set; } // ENUM('completed', 'pending', 'rejected')
        public DateTime CreatedAt { get; set; }

    }
}
