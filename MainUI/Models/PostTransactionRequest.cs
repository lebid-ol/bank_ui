namespace MainUI.Models
{
    public class PostTransactionRequest
    {
        public int AccountId { get; set; }
        public string TransactionName { get; set; } = default!;
        public string? Description { get; set; }
        public decimal AmountTransaction { get; set; }
    }
}
