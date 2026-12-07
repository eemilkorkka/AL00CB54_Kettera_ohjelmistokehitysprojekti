using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Views;
using SqlKata;
using SqlKata.Compilers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
namespace ContractApplication
{
    public partial class MainWindow : Window
    {
        public List<Contract> Contracts { get; private set; } = new List<Contract>();
        public List<Contract> _Contracts = new List<Contract>();
        public ObservableCollection<ContractInvitation> Invitations { get; private set; } = new ObservableCollection<ContractInvitation>();
        private readonly ContractController contractController;

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            contractController = new ContractController();

            if (!Session.UserId.HasValue)
            {
                MessageBox.Show("Kirjaudu sisään!", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadContracts();
            LoadInvitations();

            this.Activated += (s, e) =>
            {
                LoadContracts();
                LoadInvitations();
            };
        }

        private void LoadContracts()
        {
            var result = Session.Type == UserType.Internal ? contractController.GetAllContracts() : contractController.GetRentersContracts();

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Tapahtui virhe sopimuksia hakiessa.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<List<Contract>> contract && contract.Data != null)
            {
                Contracts = contract.Data;
                contractList.ItemsSource = Contracts;
                _Contracts = Contracts;
            }
        }

        private void SearchBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            LoadFilteredContracts();
        }

        private void LoadFilteredContracts()
        {
            string q = searchBox.Text.Trim();

            _Contracts = Contracts.Where(contract => contract.Title.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            if (q == "") { contractList.ItemsSource = Contracts; }
            else { contractList.ItemsSource = _Contracts; }
        }

        private void LoadInvitations()
        {
            var invitationsResult = contractController.GetContractInvitationsByUserId(Session.UserId.Value);

            if (!invitationsResult.Success)
            {
                MessageBox.Show(invitationsResult.Error ?? "Tapahtui virhe sopimuskutsuja hakiessa.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (invitationsResult is Result<List<ContractInvitation>> invites && invites.Data != null)
            {
                Invitations.Clear();

                foreach (var invite in invites.Data)
                {
                    Invitations.Add(invite);
                }
            }
        }

        private void ContractList_ItemDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(contractList, e.OriginalSource as DependencyObject) as ListViewItem;

            if (item?.DataContext is Contract contract)
            {
                if (Session.UserId == contract.UserId)
                {
                    ContractManagement window = new ContractManagement(contract.Id);
                    window.Show();
                }
                else
                {
                    if (Session.Type == UserType.Internal)
                    {
                        ContractReview window = new ContractReview(contract.Id);
                        window.Show();
                    }
                    else
                    {
                        ExternalContractView window = new ExternalContractView(contract.Id);
                        window.Show();
                    }
                }
            }
        }

        private void newContractButton_Click(object sender, RoutedEventArgs e)
        {
            new ContractManagement().Show();
        }


        private void Accept_Invitation_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ContractInvitation invitation)
                return;

            var result = contractController.AcceptInvitation(invitation.Id);

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Kutsun hyväksyminen epäonnistui.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Invitations.Remove(invitation);
        }

        private void Reject_Invitation_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ContractInvitation invitation)
                return;

            var result = contractController.RejectInvitation(invitation.Id);

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Kutsun hylkäys epäonnistui.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Invitations.Remove(invitation);
        }

        private void settingsButton_Click(object sender, RoutedEventArgs e)
        {
            new UserList().Show();
        }
    }
}