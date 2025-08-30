using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupermarketDAL.Models;
using SupermarketDAL.Repository;
using System.Collections.Generic;

namespace SupermarketService.Controllers
{
    [Route("api/[controller]/[action]")] //Routing
    [ApiController]
    public class StockController : Controller //Controllerbase(json is not supported) -->controller
    {
        //Xmethod
        StockRepository repository;

        public StockController()
        {
            repository = new StockRepository();
        }

        [HttpGet]
        public JsonResult GetStock()
        {
            List < Stock > stock  = repository.GetStocks();
            return Json(stock);
        }

        [HttpGet]
        public JsonResult GetById(int id)
        {
           Stock s = repository.GetStockById(id);
           return Json(s);
        }

        [HttpPost]
        public void Add(Models.Stock s)
        {
            Stock stock = new Stock();
            stock.StockId = s.StockId;
            stock.Name = s.Name;
            stock.Quantity = s.Quantity;
            repository.AddStock(stock);
         
        }

        [HttpPut]
        public JsonResult Update(Stock s)
        {
           Stock stock = repository.Update(s);
           return Json(stock);
        }

        [HttpDelete]
        public void Delete(int id)
        {
            repository.Delete(id);
        }
    }
}
