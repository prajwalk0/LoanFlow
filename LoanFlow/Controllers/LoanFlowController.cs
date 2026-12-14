using LoanFlow.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoanFlow.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class LoanFlowController : ControllerBase
    {
        private static readonly List<LoanApplication> loanApplications = new List<LoanApplication>
        {
            new LoanApplication
            {
                Id = 1,
                Amount = 5000m
            },
            new LoanApplication
            {
                Id=2,
                Amount = 10000m
            },
            new LoanApplication
            {
                Id = 3,
                Amount=25000m
            }
        };

        [HttpGet]
        public ActionResult<List<LoanApplication>> GetAll()
        {
            return Ok(loanApplications);
        }
        
    }
}
