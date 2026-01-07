namespace BankTransactionApp.Models
{
    // Customer model class
    public class Customer
    {
        public long AccountNo { get; set; }
        public string CustomerName { get; set; }
        public string AccountType { get; set; }
        public double Balance { get; set; }
        public double MinimumBalance { get; set; }
        public string MobileNumber { get; set; }
        public string EmailId { get; set; }
        public int AtmPin { get; set; }
        public bool IsActive { get; set; }
    }
}
