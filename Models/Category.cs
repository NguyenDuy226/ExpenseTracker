namespace  ExpenseTracker.API.Models
{
    public class Category
    {
        public int Id{get; set;}
        public string Name {get; set;} = string.Empty;
        public string Type {get; set;} = string.Empty;
        //1-n to transaction
        public List<Transaction> Transactions{get; set;}
        public Category()
        {
            Transactions = new List<Transaction> ();
        }
    }    
}