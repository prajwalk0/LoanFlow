namespace LoanFlow.Models
{
    public class LoanApplication
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; private set; } = "Draft";

        // writing a method --A method has a name and a return type 
        public bool IsDraft() 
        {
            return Status == "Draft";
        }

        public bool TrySubmit()
        {
            if (!IsDraft())   // reusing IsDraft() method
                return false;
            
            Status = "Submitted";
            return true;
        }
    }
}
