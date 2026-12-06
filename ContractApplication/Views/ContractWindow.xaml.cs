using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class ContractWindow : Window
    {

        private ContractController _Contractcontroller = new ContractController();
        private CommentController _commentController = new CommentController();
        private int _contractId;

        public ContractWindow(int contractId)
        {
            InitializeComponent();


            _contractId = contractId;
            var contract = _Contractcontroller.LoadContract(_contractId);
            if (contract == null) { MessageBox.Show("Sopimusken avaaminen epäonnistui."); }
            else
            {
                ContractContent.Text = contract.Body;
                PageTitle.Content = contract.Title;
            }


            LoadComment();

        }

        private void LoadComment()
        {
            CommentList.ItemsSource = _commentController.GetForContract(_contractId).Data;
            NewCommentBox.Clear();
        }

        public void postComment(string content)
        {
            _commentController.Add(_contractId, content);
            LoadComment();
        }

        private void SendCommentButton_Click(object sender, RoutedEventArgs e)
        {

            string c = NewCommentBox.Text.Trim();
            if (c == "") { MessageBox.Show("Et voi lähettää tyhjää kommenttia."); }
            else { postComment(c); }


        }
    }
}
