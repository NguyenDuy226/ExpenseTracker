namespace ExpenseTracker.API.Models
{
    public class Transaction
    {
        public int Id {get; set; }
        public string Name{get; set; } = string.Empty;
        public decimal Amount{get; set; }
        public DateTime Date{get; set; }
        public string AppUserId{get; set;} = string.Empty;
        public AppUser? AppUser {get; set;}
        public int CategoryId{get; set;}
        public Category? Category{get; set;}
        
    }
}