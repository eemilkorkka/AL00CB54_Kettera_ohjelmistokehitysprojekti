using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ContractApplication
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var list = new List<Models.Contract>
            {
                new Models.Contract { Id = 1, Title = "Vuokrasopimus - Luhtikatu 4H", Customer = "Pekka Niska", Status = "Luonnos", Updated = DateTime.Now },
                new Models.Contract { Id = 2, Title = "Liikehuoneisto - Kauppakatu 3", Customer = "Sepon suksi ja saha Oy", Status = "Odottaa", Updated = DateTime.Now.AddDays(-1) },
                new Models.Contract { Id = 3, Title = "Vuokrasopimus - Kauppakatu 5", Customer = "Kirsi Vaanikka", Status = "Hyväksytty", Updated = DateTime.Now.AddDays(-2) }
            };
            contractList.ItemsSource = list;
        }
    }
}