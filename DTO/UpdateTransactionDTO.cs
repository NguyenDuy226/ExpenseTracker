using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.API.DTO
{
    public class UpdateTransactionDTO
    {
        [Required(ErrorMessage ="Vui lòng nhập đầy đủ thông tin!")]
        public string Name {get; set;} = string.Empty;
        [Required(ErrorMessage ="Vui lòng nhập đầy đủ thông tin!")]
        public DateTime Date{get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Danh mục không hợp lệ")]
        public int CategoryId{get; set;}
        [Range(0.1, double.MaxValue, ErrorMessage ="Số tiền phải lớn hơn 0")]
        public decimal Amount{get; set; }

    }    
}