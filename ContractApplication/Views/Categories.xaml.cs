using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using ContractApplication.Models;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Categories.xaml
    /// </summary>
    public class CategoryRow
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int BlockCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public partial class Categories : Window
    {
        public ObservableCollection<CategoryRow> CategoryItems { get; }
        public Categories()
        {
            InitializeComponent();
            DataContext = this;
            
            CategoryItems = new ObservableCollection<CategoryRow>();
            CategoryItems.Add(new CategoryRow { Id = 1, Name = "Maksu", BlockCount = 3, CreatedAt = DateTime.Now });
        }
    }
}
