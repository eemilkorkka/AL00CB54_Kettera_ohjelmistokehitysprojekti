using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Block = ContractApplication.Models.Block;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for CreateContract.xaml
    /// </summary>
    public partial class CreateContract : Window, INotifyPropertyChanged
    {
        public List<Category> Categories { get; private set; }
        private CategoryService categoryService;
        private BlockController blockController;
        private List<Block> allBlocks = new List<Block>();
        private ObservableCollection<Block> filteredBlocks;
        public ObservableCollection<Block> FilteredBlocks
        {
            get 
            { 
                if (filteredBlocks == null)
                {
                    filteredBlocks = new ObservableCollection<Block>();
                }
                return filteredBlocks; 
            }
            set
            {
                if (filteredBlocks != value)
                {
                    filteredBlocks = value;
                    OnPropertyChanged(nameof(FilteredBlocks));
                }
            }
        }

        private int selectedCategoryId = 0;
        public int SelectedCategoryId
        {
            get { return selectedCategoryId; }
            set
            {
                if (selectedCategoryId != value)
                {
                    selectedCategoryId = value;
                    OnPropertyChanged(nameof(SelectedCategoryId));
                    FilterBlocksByCategory(value);
                }
            }
        }

        public Contract Contract { get; set; }
        public ObservableCollection<ContractBlock> ContractBlocks { get; set; } = new ObservableCollection<ContractBlock>();
        private ContractController contractController;

        public event PropertyChangedEventHandler PropertyChanged;

        public CreateContract()
        {
            InitializeComponent();
            this.DataContext = this;

            categoryService = new CategoryService();
            blockController = new BlockController();
            contractController = new ContractController();

            var categories = categoryService.LoadCategories();

            List<Category> items = new List<Category>
            {
                new Category
                {
                    Id = 0,
                    Name = "Kaikki",
                    BlockCount = categories.Sum(c => c.BlockCount)
                }
            };

            items.AddRange(categories);
            Categories = items;
            LoadBlocks();

            FilteredBlocks = new ObservableCollection<Block>(allBlocks);
        }

        private void LoadBlocks()
        {
            var result = blockController.GetAllBlocks();
            if (result.Success)
            {
                if (result is Result<List<Block>> blockResult)
                {
                    allBlocks = blockResult.Data ?? new List<Block>();
                }
            }
            else
            {
                allBlocks = new List<Block>();
            }
        }

        private void FilterBlocksByCategory(int categoryId)
        {
            if (categoryId == 0)
            {
                var newBlocks = new ObservableCollection<Block>(allBlocks);
                FilteredBlocks = newBlocks;
            }
            else
            {
                var filtered = allBlocks.Where(b => b.CategoryId == categoryId).ToList();
                var newBlocks = new ObservableCollection<Block>(filtered);
                FilteredBlocks = newBlocks;
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Add_ContractBlock(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Block block = (Block)button.DataContext;

            ContractBlock contractBlock = new ContractBlock();
            contractBlock.Position = ContractBlocks.Count;
            contractBlock.Title = block.Title;
            contractBlock.Body = block.Body;
            contractBlock.SourceBlockId = block.Id;

            ContractBlocks.Add(contractBlock);
        }

        private void Move_Up(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            ContractBlock contractBlock = (ContractBlock)button.DataContext;

            int oldPos = contractBlock.Position;
            int newPos = contractBlock.Position - 1;
            ContractBlocks.Move(oldPos, newPos);
            Renumber();
        }

        private void Move_Down(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            ContractBlock contractBlock = (ContractBlock)button.DataContext;

            int oldPos = contractBlock.Position;
            int newPos = contractBlock.Position + 1;
            ContractBlocks.Move(oldPos, newPos);
            Renumber();
        }

        private void Edit_ContractBlock(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            ContractBlock contractBlock = (ContractBlock)button.DataContext;

            EditBlock window = new EditBlock(contractBlock);
            window.Show();
        }

        private void Delete_ContractBlock(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            ContractBlock contractBlock = (ContractBlock)button.DataContext;

            ContractBlocks.Remove(contractBlock);
            Renumber();
        }

        private void Save_Draft(object sender, RoutedEventArgs e)
        {
            if (!Session.UserId.HasValue)
            {
                MessageBox.Show("Et ole kirjautunut sisään!", "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int userId = Session.UserId.Value;

            var result = contractController.CreateContract(
                contractName.Text,
                userId,
                ContractBlocks.ToList());

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
                MessageBox.Show("Sopimus luotu onnistuneesti!", "Sopimus luotu", MessageBoxButton.OK);
        }

        private void Renumber()
        {
            for (int i = 0; i < ContractBlocks.Count; i++)
                ContractBlocks[i].Position = i;
        }
    }
}
