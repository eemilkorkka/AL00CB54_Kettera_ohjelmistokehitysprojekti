using ContractApplication.Controllers;
using ContractApplication.Models;
using System.ComponentModel;
using System.Windows;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for InviteReviewers.xaml
    /// </summary>
    /// 

    public partial class InviteReviewers : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private List<UserInvitationSelection> userSelections;
        public List<UserInvitationSelection> UserSelections
        {
            get { return userSelections; }
            private set
            {
                if (userSelections != value)
                {
                    userSelections = value;
                    OnPropertyChanged(nameof(UserSelections));
                }
            }
        }

        private readonly ContractController contractController;
        private int contractId;

        public InviteReviewers(int contractId)
        {
            InitializeComponent();
            this.contractId = contractId;
            this.DataContext = this;
            loggedInUserInfo.Content = Session.Display();

            contractController = new ContractController();
            UserSelections = new List<UserInvitationSelection>();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var usersResult = contractController.GetInternalUsersWithInvitations(contractId);

            if (!usersResult.Success)
            {
                MessageBox.Show(usersResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (usersResult is Result<List<UserWithInvitation>> users && users.Data != null)
            {

                UserSelections = users.Data
                  .Select(u => new UserInvitationSelection(
                      u,
                      isReviewer: u.IsReviewer,
                      isApprover: u.IsApprover))
                  .ToList();

                OnPropertyChanged(nameof(UserSelections));
            }
        }

        private void SendInvites_Click(object sender, RoutedEventArgs e)
        {
            var selectedInvitations = UserSelections
                .Where(selection => selection.IsReviewer || selection.IsApprover)
                .Select(selection => new ContractInvitation
                {
                    ContractId = contractId,
                    UserId = selection.User.Id,
                    IsReviewer = selection.IsReviewer,
                    IsApprover = selection.IsApprover,
                    Approval = Approval.Pending,
                    CreatedAt = DateTime.Now
                })
                .ToList();

            if (selectedInvitations.Count == 0)
            {
                MessageBox.Show("Valitse vähintään yksi tarkastaja tai hyväksyjä.", "Varoitus", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = contractController.InviteReviewers(contractId, selectedInvitations);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show("Kutsut lähetty!", "Kutsut lähetetty onnistuneesti", MessageBoxButton.OK);
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ContractManagement window = new ContractManagement(contractId);
            window.Show();
            this.Close();
        }
    }
}
