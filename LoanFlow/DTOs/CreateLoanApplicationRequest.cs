namespace LoanFlow.DTOs
{
    public class CreateLoanApplicationRequest
    {
        public int Id { get; set; }
        public Decimal Amount { get; set; }
        //public string Status { get; set; } = "Default";
    }
}
