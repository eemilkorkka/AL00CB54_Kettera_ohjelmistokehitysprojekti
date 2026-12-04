using System.ComponentModel;

namespace ContractApplication.Models
{
    public class ContractBlock : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public int Id { get; set; }
        public int ContractId { get; set; }
        private int position;
        public int Position
        {
            get => position;
            set
            {
                if (position == value) return;
                position = value;
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(DisplayNumber));
            }
        }
        public int? SourceBlockId { get; set; }

        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        private DateTime? updatedAt;
        public DateTime? UpdatedAt
        {
            get => updatedAt;
            set
            {
                if (updatedAt == value) return;
                updatedAt = value;
                OnPropertyChanged(nameof(UpdatedAt));
                OnPropertyChanged(nameof(Origin));
            }
        }

        public string DisplayNumber => $"{Position + 1}.";
        public string Origin => UpdatedAt.HasValue ? "Muokattu tässä sopimuksessa" : "Alkuperäinen palikka";

        public ContractBlock() { }

        public ContractBlock(int id, int contractId, int position, string title, string body, DateTime createdAt, DateTime updatedAt, int? sourceBlockId = null)
        {
            Id = id;
            ContractId = contractId;
            Position = position;
            SourceBlockId = sourceBlockId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
