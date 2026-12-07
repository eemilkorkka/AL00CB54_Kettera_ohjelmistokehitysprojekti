using Humanizer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ContractApplication.Models
{
    public class Comment
    {
        #region Comment taulun sarakkeet
        public int Id { get; set; }
        public string Body { get; set; }
        public int UserId { get; set; }
        public int ContractId { get; set; }
        public DateTime CreatedAt { get; set; }
        #endregion

        // Nämä tiedot tarvitaan comment taulun sarakkeiden lisäksi kun kommentteja näytetään sopimuksessa.
        public UserType AuthorType { get; set; }
        public string AuthorName { get; set; }

        public Comment() { }

        public Comment(int id, string body, int userId, int contractId, DateTime createdAt, UserType authorType, string authorName)
        {
            Id = id;
            Body = body;
            UserId = userId;
            ContractId = contractId;
            CreatedAt = createdAt;
            AuthorType = authorType;
            AuthorName = authorName;
        }
    }
}
