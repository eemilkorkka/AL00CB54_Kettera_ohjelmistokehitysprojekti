namespace ContractApplication.Models
{
    class ContractBlock
    {
        public int Id { get; set; }
        public int ContractId { get; set; }
        public int Position { get; set; }
        public int? SourceBlockId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }

        public ContractBlock() { }

        public ContractBlock(int id, int contractId, int position, string title, string body, DateTime createdAt, int? sourceBlockId = null)
        {
            Id = id;
            ContractId = contractId;
            Position = position;
            SourceBlockId = sourceBlockId;
            Title = title;
            Body = body;
            CreatedAt = createdAt;
        }
    }
}
