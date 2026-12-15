using LoanFlow.DTOs;
using LoanFlow.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoanFlow.Controllers
{
    [ApiController]
    [Route("api/loanApplications")]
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

        [HttpGet("{id}")]
        public ActionResult <LoanApplication> GetLoanApplicationById(int id)
        {
            var loanApplication = loanApplications.FirstOrDefault(x => x.Id == id);
            if (loanApplication == null)
                return NotFound();


            return Ok(loanApplication);
        }

        [HttpPost]
        public ActionResult<LoanApplication> AddNewLoan(CreateLoanApplicationRequest request)
        {
            if (request == null)
                return BadRequest();

            var newId = loanApplications.Select(loan => loan.Id).DefaultIfEmpty(0).Max() + 1;  
            var newLoan = new LoanApplication
            {
                Id = newId,
                Amount = request.Amount,
                //Status = request.Status
            };
            loanApplications.Add(newLoan);
            return CreatedAtAction(nameof(GetLoanApplicationById),
                new { id = newLoan.Id },
                newLoan);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateLoanApplication(int id, LoanApplication updateLoanApplication)
        {
            var loanApplication = loanApplications.FirstOrDefault(x => x.Id == id);
            if (loanApplication == null)
                return NotFound();

            loanApplication.Amount = updateLoanApplication.Amount;
            loanApplication.Status = updateLoanApplication.Status;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult RemoveLoanApplication(int id)
        {
            var loanApplication = loanApplications.FirstOrDefault(x => x.Id == id);
            if (loanApplication == null)
                return NotFound();

            loanApplications.Remove(loanApplication);
            return NoContent();
        }
    }
}
