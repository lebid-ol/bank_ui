namespace MainUI.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public double Balance { get; set; }
        public double BalanceEuro { get; set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
