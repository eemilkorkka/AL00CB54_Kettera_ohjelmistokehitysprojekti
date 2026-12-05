using ContractApplication.Views;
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

            // Alla oleva koodi on testausta varten. Voi poistaa kun alkaa työstämään kotinäyttöä.

            Canvas canvas = new Canvas();
            canvas.Height = this.Height;
            canvas.Width = this.Width;

            Label label = new Label();
            label.Content = $"Olet sisäänkirjautunut käyttäjänimellä {Session.Username}, jonka rooli on {Session.Role}";
            canvas.Children.Add(label);

            this.Content = canvas;

            ContractManagement window = new ContractManagement(1);
            window.Show();
        }
    }
}