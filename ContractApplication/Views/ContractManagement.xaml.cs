using ContractApplication.Controllers;
using ContractApplication.Models;
using ContractApplication.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Block = ContractApplication.Models.Block;
using Contract = ContractApplication.Models.Contract;

namespace ContractApplication.Views
{
    /// <summary>
    /// Interaction logic for ContractManagement.xaml
    /// </summary>
    public partial class ContractManagement : Window, INotifyPropertyChanged
    {
        public List<Category> Categories { get; private set; } = new List<Category>();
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
        private int? contractId = null;
        public ObservableCollection<ContractBlock> ContractBlocks { get; set; } = new ObservableCollection<ContractBlock>();
        private ContractController contractController;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ContractManagement(int contractId)
        {
            InitializeComponent();
            Initialize();

            this.contractId = contractId;
            var result = contractController.GetContractById(contractId);

            if (!result.Success || result is not Result<Contract> { Data: not null } contractResult)
            {
                MessageBox.Show(result.Error ?? "Sopimusta ei löytynyt.", "Virhe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Contract = contractResult.Data;
            OnPropertyChanged(nameof(Contract));
            contractName.Text = Contract.Title;

            ContractBlocks.Clear();

            foreach (var block in Contract.Blocks)
                ContractBlocks.Add(block);

            Invite.Visibility = this.contractId.HasValue && Session.UserId == Contract.UserId ? Visibility.Visible : Visibility.Collapsed;
        }

        public ContractManagement()
        {
            InitializeComponent();
            Initialize();

            Invite.Visibility = Visibility.Collapsed;
        }

        private void Initialize()
        {
            this.DataContext = this;
            loggedInUserInfo.Content = Session.Display();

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

            if (oldPos == 0)
            {
                newPos = ContractBlocks.Count - 1;
            }

            ContractBlocks.Move(oldPos, newPos);
            Renumber();
        }

        private void Move_Down(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            ContractBlock contractBlock = (ContractBlock)button.DataContext;

            int oldPos = contractBlock.Position;
            int newPos = contractBlock.Position + 1;

            if (oldPos == ContractBlocks.Count - 1)
            {
                newPos = 0;
            }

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

        private void Invite_Reviewers(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            InviteReviewers window = new InviteReviewers(contractId.Value);
            window.Show();
            this.Close();
        } 

        private void Save_Draft(object sender, RoutedEventArgs e)
        {
            if (contractId.HasValue)
            {
                EditExistingContract();
            }
            else
            {
                CreateNewContract();
            }
        }

        private void EditExistingContract()
        {
            if (!contractId.HasValue)
                return;

            var result = contractController.EditContract(
                contractId.Value,
                contractName.Text,
                ContractBlocks.ToList());

            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Virhe", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
                MessageBox.Show("Sopimus muokattu onnistuneesti!", "Sopimus muokattu", MessageBoxButton.OK);
        }

        private void CreateNewContract()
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
            {
                if (result is Result<Contract> contract && contract.Data != null)
                {
                    contractId = contract.Data.Id;
                }

                MessageBox.Show("Sopimus luotu onnistuneesti!", "Sopimus luotu", MessageBoxButton.OK);
            }
             
        }

        private void Renumber()
        {
            for (int i = 0; i < ContractBlocks.Count; i++)
                ContractBlocks[i].Position = i;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (contractId == null)
            {
                MessageBox.Show("Tallenna sopimus ensin, niin voit avata esikatselun.");
                return;
            }

            new ContractWindow(contractId.Value).Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var ikkuna = new BlockCreation();
            ikkuna.ShowDialog();

            LoadBlocks();
            FilterBlocksByCategory(SelectedCategoryId);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        private void InviteRenter_Click(object sender, RoutedEventArgs e)
        {
            if (!contractId.HasValue)
                return;

            ContractApprovals window = new ContractApprovals(contractId.Value);
            window.Show();
        }
    }
}
