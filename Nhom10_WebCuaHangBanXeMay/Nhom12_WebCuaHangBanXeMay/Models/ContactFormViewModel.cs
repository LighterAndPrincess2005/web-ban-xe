using System;
using System.ComponentModel.DataAnnotations;

namespace Nhom12_WebCuaHangBanXeMay.Models
{
    public class ContactFormViewModel
    {
        [Required]
        [Display(Name = "Họ và tên")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Tiêu đề")]
        public string Subject { get; set; }

        [Required]
        [Display(Name = "Nội dung")]
        public string Message { get; set; }

        public DateTime SentAt { get; set; }

        public ContactFormViewModel()
        {
            SentAt = DateTime.Now;
        }
    }
}
