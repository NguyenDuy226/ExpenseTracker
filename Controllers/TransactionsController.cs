using System.Security.Claims;
using ExpenseTracker.API.Data;
using ExpenseTracker.API.DTO;
using ExpenseTracker.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class transactionsController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public transactionsController (AppDbContext _appDbContext)
        {
            this._appDbContext = _appDbContext;
        }
        //Lấy user id từ jwt
        private string getID()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userID))
            {
                throw new UnauthorizedAccessException("User id not found");
            }
            return userID;
        }
       
        //GET /transactions
        [HttpGet]
        public async Task<IActionResult> GetTransactions ()
        {
            var userID = getID();
            var transactions = await _appDbContext.Transactions
            .Where(t=>t.AppUserId == userID)
            .OrderByDescending(t=>t.Date)
            .Select(t => new
            {
                t.Id,
                t.Amount,
                t.Date,
                t.Name,
                t.CategoryId,
                categoryName = t.Category!.Name,
                categoryType = t.Category.Type
            })
            .ToListAsync();
            return Ok(transactions);
        }
       
        //POST /transactions
        [HttpPost]
        public async Task<IActionResult> PostTransactions(TransactionDTO model)
        {
            var userID = getID();
            var categoryExist = await _appDbContext.Categories.AnyAsync(c => c.Id ==  model.CategoryId); 
            if(!categoryExist) 
                return BadRequest("Category không tồn tại");
            var transaction = new Transaction
            {
                Name = model.Name,
                Amount = model.Amount,
                Date =  model.Date,
                CategoryId = model.CategoryId,
                AppUserId = userID
            };
            _appDbContext.Transactions.Add(transaction);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, new
            {
                transaction.Id,
                transaction.Amount,
                transaction.Name,
                transaction.Date,
                transaction.CategoryId
            });

            }
        
        //PUT /transactions/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransactions(UpdateTransactionDTO model, int id)
        {
            var userID = getID();
            var transaction = await _appDbContext.Transactions.FindAsync(id);
            if(transaction == null) 
                return NotFound();
            var categoryExist = await _appDbContext.Categories.AnyAsync(c => c.Id ==  model.CategoryId); 
            if(!categoryExist) 
                return BadRequest("Category không tồn tại");
            if(transaction.AppUserId != userID)
                return NotFound();
            transaction.Name = model.Name;
            transaction.Amount = model.Amount;
            transaction.CategoryId = model.CategoryId;
            transaction.Date = model.Date;
            await _appDbContext.SaveChangesAsync();
            return Ok(transaction);      
        }
       
        //DELETE /transactions/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {   
            var userID = getID();
            var transaction = await _appDbContext.Transactions.FindAsync(id);
            if(transaction == null)
                return NotFound();
            if(transaction.AppUserId != userID)
                return NotFound();
            _appDbContext.Transactions.Remove(transaction);
            await _appDbContext.SaveChangesAsync();
            return Ok(new
            {
                message = "Xóa giao dịch thành công"
            });
        }
       
        //GET /transactions/{id}
        [HttpGet("{id}")] 
        public async Task<IActionResult> GetById(int id)
        {
            var userID = getID();
            var transaction = await _appDbContext.Transactions.FindAsync(id);
            if(transaction == null)
                return NotFound();
            if(transaction.AppUserId != userID) 
                return NotFound();
                
            var transactions = await _appDbContext.Transactions
            .Where(t=>t.Id == id)
            .OrderByDescending(t=>t.Date)
            .Select(t => new
            {
                t.Id,
                t.Amount,
                t.Date,
                t.Name,
                t.CategoryId,
                categoryName = t.Category!.Name,
                categoryType = t.Category.Type
            })
            .FirstOrDefaultAsync();
            return Ok(transactions);
        }    
        
        //GET /transactions/summary?year=2025&month=1
        [HttpGet("summary")]
        public async Task<IActionResult> GetSum([FromQuery] int year, [FromQuery] int month)
        {
            var userID = getID();
            var transactions = await _appDbContext.Transactions
            .Include(t=>t.Category)
            .Where(t=>t.AppUserId == userID && t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

            var totalIncome = transactions
            .Where(t=>t.Category?.Type == "Income")
            .Sum(t => t.Amount);

            var totalOutcome = transactions
            .Where(t=> t.Category?.Type == "Expense")
            .Sum(t => t.Amount);

            var balance = totalIncome - totalOutcome;

            var ExpenseCategory = transactions
            .Where(t => t.Category?.Type == "Expense")
            .GroupBy(g => new {g.CategoryId, categoryName = g.Category?.Name})
            .Select(g => new
            {
                g.Key.CategoryId,
                catergoryName = g.Key.categoryName,
                totalAmount = g.Sum(t => t.Amount)
            })
            .OrderByDescending(t => t.totalAmount)
            .ToList();
            var maxExpense = ExpenseCategory.FirstOrDefault();
            return Ok(new
            {
                Year = year,
                Month = month,
                TotalIncome = totalIncome,
                TotalOutcome = totalOutcome,
                TotalBalance = balance,
                MaxExpense = maxExpense?.catergoryName ?? "Không có chi tiêu trong thời điểm này"
            });

        }
       
        //GET /transactions/summary/monthly?year=2025 
        [HttpGet("summary/monthly")]
        public async Task<IActionResult> GetSumMonthly( [FromQuery] int year)
        {
            var userID = getID();
            var transactions = await _appDbContext.Transactions
            .Include(t=> t.Category)
            .Where(t => t.AppUserId == userID && t.Date.Year == year)
            .ToListAsync();

            var monthlyTransactions = transactions
            .GroupBy(t => t.Date.Month)
            .Select(g => new
            {
                Month = g.Key,
                totalIncome = g.Where(t => t.Category?.Type == "Income").Sum(t =>t.Amount),
                totalOutcome = g.Where(t=> t.Category?.Type == "Expense").Sum(t => t.Amount)
            }).ToList();
            var fullYearReport = Enumerable.Range(1, 12).Select(m =>
            {
                var exist = monthlyTransactions.FirstOrDefault(t => t.Month == m);
                return new
                {
                    Month = m,
                    totalIncome = exist ?.totalIncome ?? 0,
                    totalOutcome = exist ?.totalOutcome ?? 0 
                } ;
            }).ToList();           
            return Ok(fullYearReport);
        }

    }
}