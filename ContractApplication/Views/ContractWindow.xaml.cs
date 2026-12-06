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
            var comment = _commentController.GetForContract(_contractId);
  

        }

        public void postComment(string content)
        {
            _commentController.Add(_contractId, content);
            _commentController.GetForContract(_contractId);
        }
    }
}
