using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ContractApplication.Models
{
    public class UserInvitationSelection : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public User User { get; }

        private bool isReviewer;
        public bool IsReviewer
        {
            get => isReviewer;
            set
            {
                if (isReviewer != value)
                {
                    isReviewer = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool isApprover;
        public bool IsApprover
        {
            get => isApprover;
            set
            {
                if (isApprover != value)
                {
                    isApprover = value;
                    OnPropertyChanged();
                }
            }
        }

        public  UserInvitationSelection(User user, bool isReviewer, bool isApprover)
        {
            User = user;
            this.isReviewer = isReviewer;
            this.isApprover = isApprover;
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}