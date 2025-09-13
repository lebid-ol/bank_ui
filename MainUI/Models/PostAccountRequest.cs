namespace MainUI.Models
{
    public class PostAccountRequest
    {
        public int UserId { get; set; }
        public string AccountName { get; set; } = default!;
        public int AccountType { get; set; }
    }
}
