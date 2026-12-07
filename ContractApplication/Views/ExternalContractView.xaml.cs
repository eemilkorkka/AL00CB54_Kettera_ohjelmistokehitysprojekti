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
    /// Interaction logic for ExternalContractView.xaml
    /// </summary>
    public partial class ExternalContractView : Window
    {
        private readonly CommentController commentController = new CommentController();
        private readonly int contractId;
        public ExternalContractView(int contractId = 1)
        {
            InitializeComponent();
            this.contractId = contractId;

            loggedInUserInfo.Text = Session.Display();

            LoadDocument();
            LoadComments();
        }



        private void LoadComments()
        {
            var tulos = commentController.GetForContract(contractId);

            if (!tulos.Success)
            {
                MessageBox.Show(tulos.Error);
                return;
            }

            commentList.ItemsSource = tulos.Data;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void sendButton_Click(object sender, RoutedEventArgs e)
        {
            var tulos = commentController.Add(contractId, commentBox.Text);

            if (!tulos.Success)
            {
                MessageBox.Show(tulos.Error);
                return;
            }

            commentBox.Clear();
            LoadComments();
        }

        // Sopimuksen sisältö kovakoodattuna toistaiseksi
        private void LoadDocument()
        {
            var palikat = new List<(string otsikko, string teksti)>
            {
                ("1 § Vuokrakohde",
                 "Vuokranantaja vuokraa vuokralaiselle osoitteessa Esimerkkikatu 5 A 3, 15100 Lahti sijaitsevan 42 m² kaksion."),

                ("2 § Vuokra-aika",
                 "Vuokrasuhde alkaa 1.1.2027 ja on voimassa toistaiseksi. Irtisanomisaika on vuokralaiselle yksi kuukausi ja vuokranantajalle kolme kuukautta."),

                ("3 § Vuokra ja maksaminen",
                 "Kuukausivuokra on 780 euroa. Vuokra maksetaan kuukauden 5. päivään mennessä vuokranantajan ilmoittamalle tilille."),

                ("4 § Vakuus",
                 "Vuokralainen maksaa ennen vuokrasuhteen alkamista yhden kuukauden vuokraa vastaavan vakuuden."),
            };


            foreach (var palikka in palikat)
            {
                documentPanel.Children.Add(new TextBlock
                {
                    Text = palikka.otsikko,
                    FontWeight = FontWeights.Bold,
                    FontSize = 15,
                    Margin = new Thickness(0, 0, 0, 6)
                });

                documentPanel.Children.Add(new TextBlock
                {
                    Text = palikka.teksti,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 20)
                });



            }
        }
    }
}