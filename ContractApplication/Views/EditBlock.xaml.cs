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
        private BlockController blockController = new BlockController();
        private CategoryService categoryService = new CategoryService();
        public List<Category> Categories { get; private set; }
        public int SelectedCategory { get; set; }
        public Block? BlockToEdit { get; private set; }
        public ContractBlock? ContractBlockToEdit { get; private set; }

        private int blockId;
        private bool isContractBlock = false;

        #region UI bindingia varten
        public string? DisplayTitle
        {
            get => isContractBlock && ContractBlockToEdit != null ? ContractBlockToEdit.Title : BlockToEdit?.Title;
            set
            {
                if (isContractBlock && ContractBlockToEdit != null)
                    ContractBlockToEdit.Title = value;
                else if (BlockToEdit != null)
                    BlockToEdit.Title = value;
            }
        }

        public string? DisplayBody
        {
            get => isContractBlock && ContractBlockToEdit != null ? ContractBlockToEdit.Body : BlockToEdit?.Body;
            set
            {
                if (isContractBlock && ContractBlockToEdit != null)
                    ContractBlockToEdit.Body = value;
                else if (BlockToEdit != null)
                    BlockToEdit.Body = value;
            }
        }
        #endregion

        public EditBlock(int blockId)
        {
            InitializeComponent();
            this.blockId = blockId;
            isContractBlock = false;
            loggedInUserInfo.Content = Session.Display();

            Categories = categoryService.LoadCategories();
            var blockToEdit = LoadBlockData(blockId);

            if (blockToEdit != null)
            {
                SelectedCategory = blockToEdit.CategoryId;
                BlockToEdit = blockToEdit;
            }

            
            this.DataContext = this;
        }

        public EditBlock(ContractBlock contractBlock)
        {
            InitializeComponent();
            blockId = contractBlock.Id;
            isContractBlock = true;
            ContractBlockToEdit = contractBlock;
            loggedInUserInfo.Content = Session.Display();

            Categories = categoryService.LoadCategories();

            if (contractBlock.SourceBlockId.HasValue)
            {
                var blockData = LoadBlockData(contractBlock.SourceBlockId.Value);
                if (blockData != null)
                {
                    SelectedCategory = blockData.CategoryId;
                }
            }

            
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
            if (isContractBlock && ContractBlockToEdit != null)
            {
                ContractBlockToEdit.Title = blockName.Text;
                ContractBlockToEdit.Body = body.Text;
                ContractBlockToEdit.UpdatedAt = DateTime.Now;
                this.Close();
            }
            else if (!isContractBlock && BlockToEdit != null)
            {
                var result = blockController.EditBlock(blockId, blockName.Text, body.Text, SelectedCategory);

                if (!result.Success)
                {
                    MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                this.Close();
            }
        }

        public void Copy_Click(object sender, RoutedEventArgs e)
        {
            if (!isContractBlock && BlockToEdit != null)
            {
                BlockCreation blockCopyWindow = new BlockCreation(blockId);
                blockCopyWindow.Show();
                this.Close();
            }
        }

        public void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (!isContractBlock)
            {
                Blocks window = new Blocks();
                window.Show();
            }
            this.Close();
        }
    }
}
