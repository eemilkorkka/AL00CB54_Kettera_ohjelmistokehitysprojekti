using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public enum Approval
    {
        Pending,
        Approved,
        Rejected
    }

    public enum Status
    {
        Pending,
        Accepted,
        Rejected
    }

    public class ContractInvitation
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public int UserId { get; set; }
        public bool IsApprover { get; set; } = false;
        public bool IsReviewer { get; set; } = false;
        public bool IsRenter { get; set; } = false;
        public Status Status { get; set; } = Status.Pending;
        public Approval Approval { get; set; } = Approval.Pending;
        public DateTime ApprovalDecidedAt { get; set; } 
        public DateTime CreatedAt { get; set; }

        public string? ContractTitle { get; set; }

        public ContractInvitation() { }

        public ContractInvitation(int id, int contractId, int userId, bool isApprover, bool isReviewer, 
            bool isRenter, Status status, Approval approval, DateTime approvalDecidedAt, DateTime createdAt, string? contractTitle)
        {
            Id = id;
            ContractId = contractId;
            UserId = userId;
            IsApprover = isApprover;
            IsReviewer = isReviewer;
            IsRenter = isRenter;
            Status = status; 
            Approval = approval;
            ApprovalDecidedAt = approvalDecidedAt;
            CreatedAt = createdAt;
            ContractTitle = contractTitle;
        }
    }
}
