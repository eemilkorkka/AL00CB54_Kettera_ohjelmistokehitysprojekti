using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Services;
using System.Windows;
using Block = ContractApplication.Models.Block;


namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for EditBlock.xaml
    /// </summary>
    public partial class EditBlock : Window
    {
        private BlockController blockController;
        private CategoryService categoryService;
        public List<Category> Categories { get; private set; }
        public int SelectedCategory { get; set; }
        public Block? BlockToEdit { get; private set; }
        private int blockId;

        public EditBlock(int blockId)
        {
            blockController = new BlockController();
            this.blockId = blockId;

            categoryService = new CategoryService();
            Categories = categoryService.LoadCategories();
            var blockToEdit = LoadBlockData(blockId);

            if (blockToEdit != null)
            {
                SelectedCategory = blockToEdit.CategoryId;
                BlockToEdit = blockToEdit;
            }

            InitializeComponent();
            this.DataContext = this;
        }

        private Block? LoadBlockData(int id)
        {
            var result = blockController.GetBlockById(id);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            if (result is Result<Block> block && block.Data != null)
            {
                return block.Data;
            }

            return null;
        }

        public void Save_Click(object sender, RoutedEventArgs e)
        {
            var result = blockController.EditBlock(blockId, blockName.Text, body.Text, SelectedCategory);

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            this.Close();
        }

        public void Copy_Click(object sender, RoutedEventArgs e)
        {
            BlockCreation blockCopyWindow = new BlockCreation(blockId);
            blockCopyWindow.Show();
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
