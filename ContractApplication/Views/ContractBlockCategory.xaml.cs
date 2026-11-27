using ContractApplication.Controllers;
using System;
using System.Collections.Generic;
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

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for ContractBlockCategory.xaml
    /// </summary>
    public partial class ContractBlockCategory : Window
    {
        private ContractBlocksController controller = new ContractBlocksController();
        public ContractBlockCategory()
        {
            InitializeComponent();
            controller.Load();


            // Sit niitä juttuja... ja erikseen nappi actionsit jne jne

        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void ListBox_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
