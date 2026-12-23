using LoanFlow.Data;
using LoanFlow.DTOs;
using LoanFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanFlow.Controllers
{
    [ApiController]
    [Route("api/loanApplications")]
    public class LoanFlowController : ControllerBase
    {
        private readonly LoanFlowDbContext _context;
        public LoanFlowController(LoanFlowDbContext context)
        {
            _context = context;
        }
        //private static readonly List<LoanApplication> loanApplications = new List<LoanApplication>
        //{
        //    new LoanApplication
        //    {
        //        Id = 1,
        //        Amount = 5000m
        //    },
        //    new LoanApplication
        //    {
        //        Id=2,
        //        Amount = 10000m
        //    },
        //    new LoanApplication
        //    {
        //        Id = 3,
        //        Amount=25000m
        //    }
        //};

        [HttpGet]
        public async Task<ActionResult<List<LoanApplication>>> GetAll()
        {
            var loanApplications = await _context.LoanApplications
                .AsNoTracking()      // Read the loans without tracking the loaded objects.
                .OrderBy(loan => loan.Id)     // this ensures the list in asceding ID order
                .ToListAsync();
            return Ok(loanApplications);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult <LoanApplication>> GetLoanApplicationById(int id)
        {
            var loanApplication = await _context.LoanApplications
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (loanApplication == null)
                return NotFound();


            return Ok(loanApplication);
        }

        [HttpPost]
        public async Task<ActionResult<LoanApplication>> AddNewLoan(CreateLoanApplicationRequest request)
        {
            if (request == null)
                return BadRequest();

            //var newId = loanApplications.Select(loan => loan.Id).DefaultIfEmpty(0).Max() + 1;  
            if (request.Amount <= 0)
                return BadRequest("Loan must be greater than zero");
            var newLoan = new LoanApplication
            {
                Amount = request.Amount,
                //Status = request.Status
                //Status = "Draft" --> as we've set the status private 
            };
            _context.LoanApplications.Add(newLoan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLoanApplicationById),
                new { id = newLoan.Id },
                newLoan);
        }

        [HttpPost("{id}/submit")]
        public async Task<IActionResult> SubmitLoanApplication (int id)
        {
            var loanApplication = await _context.LoanApplications.FindAsync(id);
            if (loanApplication == null)
                return NotFound();
            //if (loanApplication.Status != "Draft")
            if (!loanApplication.TrySubmit())
                return Conflict("Only loan drafts can be submitted");

            //loanApplication.Status = "Submitted";
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoanApplication(int id, UpdateLoanApplicationRequest updateLoanApplicationRequest)
        {
            if (updateLoanApplicationRequest == null)
                return BadRequest();

            if (updateLoanApplicationRequest.Amount <= 0)
                return BadRequest("Amount must be greater than zero");

            var loan = await _context.LoanApplications.FindAsync(id);
            if (loan == null)
                return NotFound();
            //if (loan.Status != "Draft")
            if (!loan.IsDraft())
                return Conflict("Only draft loans can be edited!");
            loan.Amount = updateLoanApplicationRequest.Amount;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveLoanApplication(int id)
        {
            var loanApplication = await _context.LoanApplications.FindAsync(id);
            if (loanApplication == null)
                return NotFound();

            if (!loanApplication.IsDraft())
                return Conflict("Only draft loan can be deleted");
            _context.LoanApplications.Remove(loanApplication);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
