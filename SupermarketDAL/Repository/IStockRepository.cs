using SupermarketDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupermarketDAL.Repository
{
    public interface IStockRepository
    {
        public List<Stock> GetStocks();
        public void AddStock(Stock stock);
        public Stock Update(Stock stock);
        public void Delete(int id);
        public Stock GetStockById(int id);
    }
}
