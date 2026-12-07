using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Services;
using System.Windows;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for BlockCreation.xaml
    /// </summary>
    public partial class BlockCreation : Window
    {
        private readonly CategoryService categoryService = new CategoryService();
        public List<Category> Categories { get; private set; } = new List<Category>();
        public int SelectedCategory { get; set; }
        private readonly BlockController blockController = new BlockController();
        private int? blockIdToCopy;

        public BlockCreation()
        {
            InitializeWindow(null); 
            loggedInUserInfo.Content = Session.Display();

        }

        public BlockCreation(int blockIdToCopy)
        {
            this.blockIdToCopy = blockIdToCopy;
            InitializeWindow(blockIdToCopy);
            loggedInUserInfo.Content = Session.Display();
        }

        private void InitializeWindow(int? blockIdToCopy)
        {
            Categories = categoryService.LoadCategories();

            InitializeComponent();
            this.DataContext = this;

            if (blockIdToCopy.HasValue)
            {
                var blockResult = blockController.GetBlockById(blockIdToCopy.Value);

                if (!blockResult.Success)
                {
                    MessageBox.Show(blockResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (blockResult is Result<Block> block)
                {
                    if (block.Data != null)
                    {
                        blockName.Text = block.Data.Title;
                        body.Text = block.Data.Body;
                        SelectedCategory = block.Data.CategoryId;
                        this.Title = $"Kopioi palikka: {block.Data.Title}";
                    }
                    else
                    {
                        MessageBox.Show(blockResult.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        public void Save_Click(object sender, RoutedEventArgs e)
        {
            Result result;

            if (blockIdToCopy.HasValue)
                result = blockController.CopyBlock(blockName.Text, body.Text, SelectedCategory, blockIdToCopy.Value);
            else
                result = blockController.CreateNewBlock(blockName.Text, body.Text, SelectedCategory);

            if (!result.Success)
            {
                MessageBox.Show(
                    result.Error,
                    "Virhe",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            this.Close();
        }

        public void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Blocks window = new Blocks();
            window.Show();
            this.Close();
        }
    }
}
