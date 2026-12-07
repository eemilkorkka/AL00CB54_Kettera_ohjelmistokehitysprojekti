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
        private int _contractId;

        public ContractWindow(int contractId)
        {
            InitializeComponent();
            loggedInUserInfo.Content = Session.Display();

            _contractId = contractId;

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
    }
}
