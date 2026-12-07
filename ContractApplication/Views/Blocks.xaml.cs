using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Block = ContractApplication.Models.Block;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for Blocks.xaml
    /// </summary>
    public partial class Blocks : Window, INotifyPropertyChanged
    {
        private readonly CategoryService categoryService;
        private List<Category> categories = new List<Category>();

        private List<Block> allBlocks = new List<Block>();
        private List<Block> blocksToDisplay = new List<Block>();
        private Block? selectedBlock = null;
        private readonly BlockController blockController;
        private int selectedCategoryIndex = 0;

        public int SelectedCategoryIndex
        {
            get => selectedCategoryIndex;
            set
            {
                if (selectedCategoryIndex != value)
                {
                    selectedCategoryIndex = value;
                    OnPropertyChanged(nameof(SelectedCategoryIndex));
                }
            }
        }

        public List<Category> Categories
        {
            get => categories;
            private set
            {
                if (categories != value)
                {
                    categories = value;
                    OnPropertyChanged(nameof(Categories));
                }
            }
        }

        public List<Block> BlocksToDisplay
        {
            get => blocksToDisplay;
            private set
            {
                if (blocksToDisplay != value)
                {
                    blocksToDisplay = value;
                    OnPropertyChanged(nameof(blocksToDisplay));
                }
            }
        }

        public Block SelectedBlock
        {
            get => selectedBlock;
            set
            {
                if (selectedBlock != value)
                {
                    selectedBlock = value;
                    OnPropertyChanged(nameof(SelectedBlock));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public Blocks()
        {
            InitializeComponent();
            loggedInUserInfo.Content = Session.Display();
            this.DataContext = this;

            categoryService = new CategoryService();
            var categories = categoryService.LoadCategories();

            List<Category> items = new List<Category>
            {
                new Category
                {
                    Name = "Kaikki",
                    BlockCount = categories.Sum(c => c.BlockCount)
                }
            };

            items.AddRange(categories);
            Categories = items;
            CategoryList.SelectedIndex = SelectedCategoryIndex;

            blockController = new BlockController();
            LoadBlocks();
        }

        private void LoadBlocks()
        {
            var blocksResult = blockController.GetAllBlocks();

            if (!blocksResult.Success)
            {
                MessageBox.Show(blocksResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (blocksResult is Result<List<Block>> blocks)
            {
                allBlocks = blocks.Data ?? new List<Block>();
                BlocksToDisplay = allBlocks;
            }
        }

        private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedCategory = Categories[SelectedCategoryIndex].Name;

            if (selectedCategory == "Kaikki")
            {
                BlocksToDisplay = allBlocks;
                return;
            }

            // Ei tehdä uutta kyselyä tietokantaan, vaan filteröidään allBlocks listan perusteella
            var filtered = allBlocks
                .Where(b => b.CategoryName == selectedCategory)
                .ToList();

            BlocksToDisplay = filtered;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void newBlockButton_Click(object sender, RoutedEventArgs e)
        {
            BlockCreation window = new BlockCreation();
            window.Show();
            this.Close();
        }

        private void copyButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedBlock == null)
                return;

            BlockCreation window = new BlockCreation(selectedBlock.Id);
            window.Show();
            this.Close();
        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedBlock == null)
                return;

            EditBlock window = new EditBlock(selectedBlock.Id);
            window.Show();
            this.Close();
        }

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
