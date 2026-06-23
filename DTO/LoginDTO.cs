using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.API.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage ="Vui lòng nhập địa chỉ email!")]
        [EmailAddress(ErrorMessage ="Vui Lòng nhập đúng định dạng email!")]
        public string Email {get; set;}=string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        [MinLength(6,ErrorMessage ="Độ dài mật khẩu phải có ít nhất 6 ký tự")]
        public string Password { get; set; } = string.Empty;
    }
}