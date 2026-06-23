using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.API.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage ="Vui lòng nhập tên!")]
        [MinLength(3,ErrorMessage ="Tên phải có ít nhất 6 ký tự")]
        public string Name {get; set; } = string.Empty;
        [Required(ErrorMessage ="Vui lòng nhập địa chỉ email!")]
        [EmailAddress(ErrorMessage ="Vui Lòng nhập đúng định dạng email!")]
        public string Email {get; set;}=string.Empty;
        [Required(ErrorMessage ="Vui lòng nhập mật khẩu!")]
        [MinLength(6,ErrorMessage ="Độ dài mật khẩu phải có ít nhất 6 ký tự")]
        public string Password{get; set;}= string.Empty;
        [Required(ErrorMessage ="Vui lòng xác nhận mật khẩu!")]
        [MinLength(6,ErrorMessage ="Độ dài mật khẩu phải có ít nhất 6 ký tự")]
        [Compare("Password", ErrorMessage ="Mật khẩu không khớp!")]
        public string ConfirmPassword{get; set;} = string.Empty;
    }
}