using ContractApplication.Controllers;
using ContractApplication.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for ContractApprovals.xaml
    /// </summary>
    public partial class ContractApprovals : Window, INotifyPropertyChanged
    {
        private int? contractId = null;
        private readonly ContractController contractController;
        private readonly UserController userController;
        public List<Approver> Approvers { get; private set; } = new List<Approver>();
        private Contract contract;
        public string WindowTitle => $"Hyväksyntä — {contract.Title}";

        private string tenantEmail = "";

        public string TenantEmail
        {
            get => tenantEmail;
            set
            {
                tenantEmail = value;
                OnPropertyChanged(nameof(CanInviteTenant));
            }
        }

        public bool AllApproved =>
            Approvers.Any() && Approvers.All(a => a.ApprovalStatus == ApprovalStatus.Approved);

        public bool CanInviteTenant => AllApproved && IsValidEmail(TenantEmail);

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

        public event PropertyChangedEventHandler? PropertyChanged;

        public ContractApprovals(int contractId)
        {
            InitializeComponent();
            this.DataContext = this;
            this.contractId = contractId;
            loggedInUserInfo.Content = Session.Display();

            contractController = new ContractController();
            userController = new UserController();

            LoadContract();
            LoadApprovers();

            this.Activated += (s,e) =>
            {
                LoadApprovers();
                OnPropertyChanged(nameof(Approvers));
                OnPropertyChanged(nameof(AllApproved));
                OnPropertyChanged(nameof(InviteDescription));
                OnPropertyChanged(nameof(CanInviteTenant));

            };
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

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email.Trim());
                return addr.Address == email.Trim();
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void Invite_Renter_Click(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            var userResult = userController.GetUserByEmail(tenantEmail);

            if (!userResult.Success)
            {
                MessageBox.Show(userResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ContractInvitation invitation = new ContractInvitation();

            if (userResult is Result<User> user && user.Data != null)
            {
                invitation.ContractId = contractId.Value;
                invitation.UserId = user.Data.Id;
                invitation.IsReviewer = true;
                invitation.IsRenter = true;
                invitation.IsApprover = false;
                invitation.CreatedAt = DateTime.Now;
            }

            var inviteResult = contractController.InviteReviewers(contractId.Value, new List<ContractInvitation> { invitation });

            if (!inviteResult.Success)
            {
                MessageBox.Show(userResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show("Vuokralainen kutsuttu onnistuneesti.", "Vuokralainen kutsuttu", MessageBoxButton.OK);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
