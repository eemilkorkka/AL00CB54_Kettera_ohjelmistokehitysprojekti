using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ContractApplication.Models
{
    public class ContractBlock
    {

        public int Id { get; set; }
        public int Contract_id { get; set; }
        public int Category_id { get; set; }
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime created_at { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string created_at { get; set; } = "";
    }

}




