namespace MainUI.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string TransactionName { get; set; }
        public string Description { get; set; }
        public double AmountTransaction { get; set; }
        public DateTime Created { get; set; }
    }
}
