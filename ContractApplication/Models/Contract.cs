using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    internal class Contract
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Customer { get; set; }
        public string Status { get; set; }
        public DateTime Updated { get; set; }
    }
}
