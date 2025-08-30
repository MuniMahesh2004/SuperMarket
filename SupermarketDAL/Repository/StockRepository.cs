using SupermarketDAL.Models;

namespace SupermarketDAL.Repository
{
    public class StockRepository:IStockRepository
    {
        SupermarketDALContext context;

        public StockRepository()
        {
            context = new SupermarketDALContext();
        }


        public List<Stock> GetStocks()
        {
            List<Stock> result = new List<Stock>();

            try
            {
                result = context.Stocks.ToList();
            }
            catch (Exception ex)
            {

            }

            return result;
        }

        public void AddStock(Stock stock)
        {
            try
            {
                context.Stocks.Add(stock);
                context.SaveChanges();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Stock Update(Stock stock)
        {
            Stock stock1 = context.Stocks.Find(stock.StockId);
            try
            {
                stock1.Name = stock.Name;
                stock1.Quantity = stock.Quantity;
                context.SaveChanges();

            }
            catch (Exception)
            {

                throw;
            }

            return stock1;
        }

        public void Delete(int id)
        {
            Stock s = context.Stocks.Find(id);
            try
            {
                context.Stocks.Remove(s);
                context.SaveChanges();
            }
            catch (Exception)
            {

                throw;
            }


        }


        public Stock GetStockById(int id)
        {
            Stock s = context.Stocks.Find(id);
            return s;

        }




    }
}
