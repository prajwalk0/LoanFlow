namespace LoanFlow.Models
{
    public class LoanApplication
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Default";
    }
}
