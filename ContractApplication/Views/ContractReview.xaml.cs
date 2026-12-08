using ContractApplication.Controllers;
using ContractApplication.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Contract = ContractApplication.Models.Contract;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for ContractReview.xaml
    /// </summary>
    public partial class ContractReview : Window
    {
        public Contract Contract { get; private set; }
        public List<Approver> Approvers { get; private set; }
        //public List<ContractBlock> Blocks { get; private set; }
        private int? contractId = null;
        private readonly ContractController contractController;

        public ContractReview(int contractId)
        {
            InitializeComponent();
            this.DataContext = this;
            this.contractId = contractId;
            loggedInUserInfo.Content = Session.Display();

            contractController = new ContractController();
            
            LoadContract();
            LoadApprovers();
           
        }

        private void LoadContract()
        {
            if (!contractId.HasValue)
                return;

            var contractResult = contractController.GetContractById(contractId.Value);

            if (!contractResult.Success)
            {
                MessageBox.Show(contractResult.Error ?? "sSopimusta ei löytynyt.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (contractResult is Result<Contract> contract && contract.Data != null)
                Contract = contract.Data;
        }

        private void LoadApprovers()
        {
            if (!contractId.HasValue)
                return;

            var approversResult = contractController.GetApproversByContractId(contractId.Value);

            if (!approversResult.Success)
            {
                MessageBox.Show(approversResult.Error ?? "Tarkastajien hakeminen epäonnistui", "Virhe",
                   MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (approversResult is Result<List<Approver>> approvers && approvers.Data != null)
                Approvers = approvers.Data;
        }

        private void Preview_Click(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            ContractWindow window = new ContractWindow(contractId.Value);
            window.Show();
            this.Close();
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            var result = contractController.ApproveContract(contractId.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Jokin meni pieleen sopimusta hyväksyessä", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show("Sopimus hyväksytty onnistuneesti!", "Sopimus hyväksytty", MessageBoxButton.OK);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            var result = contractController.RejectContract(contractId.Value);

            if (!result.Success)
            {
                MessageBox.Show(result.Error ?? "Jokin meni pieleen sopimusta hylätessä", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                MessageBox.Show("Sopimus hylätty onnistuneesti!", "Sopimus hylätty", MessageBoxButton.OK);
            }
        }
    }
}
