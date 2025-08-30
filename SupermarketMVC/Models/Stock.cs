using System.ComponentModel.DataAnnotations;

namespace SupermarketMVC.Models
{
    public class Stock
    {
        public int StockId { get; set; }
        //data annotation
        [Required]
        [StringLength(15,ErrorMessage ="Name should not exceed 15 for stock ")] //
        public string Name { get; set; }
        [Required]
        [Range(1,int.MaxValue, ErrorMessage ="Quantity cannot be less than 1")]
        public int Quantity { get; set; }

    }
}
