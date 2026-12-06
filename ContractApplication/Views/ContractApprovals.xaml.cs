using ContractApplication.Controllers;
using ContractApplication.Models;
using System.Windows;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for ContractApprovals.xaml
    /// </summary>
    public partial class ContractApprovals : Window
    {
        private int? contractId = null;
        private readonly ContractController contractController;
        public List<Approver> Approvers { get; private set; } = new List<Approver>();
        private Contract contract;
        public string WindowTitle => $"Hyväksyntä — {contract.Title}";
        public bool CanInviteTenant => Approvers.Any() && Approvers.All(a => a.ApprovalStatus == ApprovalStatus.Approved);
        public string InviteDescription
        {
            get
            {
                var waiting = Approvers
                    .Where(a => a.ApprovalStatus != ApprovalStatus.Approved)
                    .Select(a => a.FullName)
                    .ToList();

                return waiting.Count == 0
                    ? "Kaikki hyväksymisvastuulliset ovat hyväksyneet sopimuksen. Voit nyt kutsua vuokralaisen."
                    : "Sopimuksen voi lähettää vuokralaiselle vasta kun KAIKKI hyväksymisvastuulliset ovat hyväksyneet sen. " +
                      $"Odottaa vielä: {string.Join(", ", waiting)}.";
            }
        }

        public ContractApprovals(int contractId)
        {
            InitializeComponent();
            this.DataContext = this;
            this.contractId = contractId;

            contractController = new ContractController();

            LoadContract();
            LoadApprovers();
        }

        private void LoadContract()
        {
            if (!contractId.HasValue)
                return;

            var result = contractController.GetContractById(contractId.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<Contract> contract && contract.Data != null)
            {
                this.contract = contract.Data;
            }
        }

        private void LoadApprovers()
        {
            if (!contractId.HasValue)
                return;

            var result = contractController.GetApproversByContractId(contractId.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<List<Approver>> approvers && approvers.Data != null)
            {
                Approvers = approvers.Data;
            }
        }
    }
}
