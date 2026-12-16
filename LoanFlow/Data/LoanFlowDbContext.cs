using LoanFlow.Models;
using Microsoft.EntityFrameworkCore;
namespace LoanFlow.Data
{
    public class LoanFlowDbContext: DbContext
    {
        public LoanFlowDbContext(DbContextOptions<LoanFlowDbContext> options)
            : base(options)
        {

        }
        public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();
    }
}
