using ContractApplication.Controllers;
using ContractApplication.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace ContractApplication.Views
{
    public partial class UserList : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

        private readonly ICollectionView usersView;
        private readonly UserController userController;

        private string searchText = "Hae nimellä tai sähköpostilla";
        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    ApplyFilter();
                }
            }
        }

        public UserList()
        {
            InitializeComponent();
            this.DataContext = this;
            loggedInUserInfo.Content = Session.Display();

            usersView = CollectionViewSource.GetDefaultView(Users);

            userController = new UserController();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var result = userController.GetAllUsers();

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<List<User>> users && users.Data != null)
            {
                foreach (var user in users.Data)
                {
                    Users.Add(user);
                }
            }
        }

        private void ApplyFilter()
        {
            var text = SearchText.Trim();

            usersView.Filter = string.IsNullOrEmpty(text)
                ? null
                : item =>
                {
                    var u = (User)item;
                    return (u.FullName?.Contains(text, StringComparison.CurrentCultureIgnoreCase) ?? false)
                        || (u.Email?.Contains(text, StringComparison.CurrentCultureIgnoreCase) ?? false);
                };
        }

        private void NewUser_Click(object sender, RoutedEventArgs e)
        {
            CreateUser window = new CreateUser();
            window.Show();
            this.Close();
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}