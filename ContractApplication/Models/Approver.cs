using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Models
{
    public class Approver : User
    {
        public ApprovalStatus ApprovalStatus { get; set; }
        public DateTime ApprovedAt { get; set; }

        public string Approval => $"{GetApprovalStatus(ApprovalStatus)}";

        public Approver() { }

        public Approver(ApprovalStatus approvalStatus, DateTime approvedAt)
        {
            ApprovalStatus = approvalStatus;
            ApprovedAt = approvedAt;
        }

        private string GetApprovalStatus(ApprovalStatus approvalStatus)
        {
            switch(approvalStatus)
            {
                case ApprovalStatus.Approved:
                    return "Hyväksytty";

                case ApprovalStatus.Pending:
                    return "Odottaa hyväksyntää";

                case ApprovalStatus.Rejected:
                    return "Hylätty";
            }

            return "";
        }
    }
}
