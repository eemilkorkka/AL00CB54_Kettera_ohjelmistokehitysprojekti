using Humanizer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace ContractApplication.Models
{
    public enum ContractStatus
    {
        Draft,     
        InReview,  
        Approved, 
        Rejected   
    }

    public enum InvitationStatus
    {
        Pending,
        Accepted,
        Rejected
    }

    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Contract
    {
        public int Id { get; set; }
        public string Title { get; set; }         
        public int UserId { get; set; }           
        public ContractStatus Status { get; set; } = ContractStatus.Draft;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<ContractBlock> Blocks { get; set; } = new List<ContractBlock>();
        //public List<ContractInvitation> Invitations { get; set; } = new List<ContractInvitation>();
        //public List<Comment> Comments { get; set; } = new List<Comment>();

        public Contract() { }

        public Contract(int id, string title, int userId, ContractStatus status, List<ContractBlock> contractBlocks,
                        DateTime createdAt, DateTime updatedAt)
        {
            Id = id;
            Title = title;
            UserId = userId;
            Status = status;
            Blocks = contractBlocks;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
