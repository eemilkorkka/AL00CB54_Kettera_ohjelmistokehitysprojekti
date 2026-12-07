using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
using ContractApplication.Controllers;
using ContractApplication.Models;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class ContractWindow : Window
    {

        private ContractController _Contractcontroller = new ContractController();
        private CommentController _commentController = new CommentController();
        private Contract Contract { get; set; }
        private int _contractId;
        private int? _selectedBlockId;

        public ContractWindow(int contractId)
        {
            InitializeComponent();
            loggedInUserInfo.Content = Session.Display();

            _contractId = contractId;
<<<<<<< HEAD
            LoadContract();
=======

            var tulos = _Contractcontroller.GetContractById(_contractId) as Result<Contract>;

            if (tulos == null || !tulos.Success || tulos.Data == null)
            {
                MessageBox.Show("Sopimuksen avaaminen epäonnistui.");
            }
            else
            {
                PageTitle.Content = tulos.Data.Title;
                ContractContent.Text = string.Join("\n\n",
                    tulos.Data.Blocks.Select(b => $"{b.Title}\n{b.Body}"));
            }


>>>>>>> 22a448e6a50f99e75fa2334a6fca7176026e11fb
            LoadComment();
        }

<<<<<<< HEAD
        private void LoadContract()
        {
            var result = _Contractcontroller.GetContractById(_contractId);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (result is Result<Contract> contract && contract.Data != null)
            {
                Contract = contract.Data;
                PageTitle.Content = Contract.Title;
                ContractContent.ItemsSource = Contract.Blocks;
            }
        }

=======
>>>>>>> 22a448e6a50f99e75fa2334a6fca7176026e11fb
        private void LoadComment()
        {
            var result = _commentController.GetForContract(_contractId);

            if (!result.Success || result.Data == null)
            {
                CommentList.ItemsSource = null;
                NewCommentBox.Clear();
                return;
            }

            var comments = result.Data;

            foreach (var comment in comments)
            {
                if (comment.ContractBlockId.HasValue)
                {
                    var block = Contract?.Blocks.FirstOrDefault(b => b.Id == comment.ContractBlockId.Value);
                    comment.BlockName = block?.Title;
                }
            }

            CommentList.ItemsSource = comments;
            NewCommentBox.Clear();
        }

        public void postComment(string content)
        {
            _commentController.Add(_contractId, content, _selectedBlockId);
            _selectedBlockId = null;
            LoadComment();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void SendCommentButton_Click(object sender, RoutedEventArgs e)
        {

            string c = NewCommentBox.Text.Trim();
            if (c == "") { MessageBox.Show("Et voi lähettää tyhjää kommenttia."); }
            else { postComment(c); }

        }

        private void SetCommentId_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is not ContractBlock block)
                return;

            _selectedBlockId = block.Id;
            NewCommentBox.Focus();
        }
    }
}
