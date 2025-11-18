using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Models
{
    [Index(nameof(Code),IsUnique =true)]
    public class Promotion
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        [ValidateNever]
        public Product Product { get; set; }

        //عشان نعرف مين اللى عمل الكود
        //public string ApplicationUserId { get; set; }
        //public ApplicationUser ApplicationUser { get; set; }

        public DateTime PublishAt { get; set; }= DateTime.Now;
        public DateTime ValidTo {  get; set; }
        public bool IsValid { get; set; }=true;
        
        public string Code { get; set; }
        public decimal Discount { get; set; }   
    }
}
