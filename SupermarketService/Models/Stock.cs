using System.ComponentModel.DataAnnotations;

namespace SupermarketService.Models
{
    public class Stock
    {


        public int StockId { get; set; }
        [Required]
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
}
