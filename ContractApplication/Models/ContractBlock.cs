namespace ContractApplication.Models
{
    class ContractBlock
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        public ContractBlock() { }

        public ContractBlock(int id, int contractId, int categoryId, string title, string body, DateTime createdAt)
        {
            Id = id;
            ContractId = contractId;
            CategoryId = categoryId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
        }
    }
}
