using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using SupermarketDAL.Models;
using SupermarketDAL.Repository;
using System.Collections.Generic;

namespace SupermarketMVC.Controllers
{
    //controllername : Stock
    public class StockController : Controller
    {
        IStockRepository repository;

        public StockController(IStockRepository repo) //Dependencies injected
        {
            repository = repo;
            //repository = new StockRepository();
        }
        //action -->  methods inside the controller that invokes repo methods

        //GetStocks
        public IActionResult GetStock()
        {
            List < Stock > list = repository.GetStocks();
            return View(list);
        }
        //HttpVerbs --> metadata --> [HttpGet], HttpPost, HttpPut, HttpDelete


        //Create
        public IActionResult Add() //OBJ Are not allowed in url path
        {
            return View(); //new page where we can add item details
        }

        [HttpPost] //httpverbs --> metadata post - add
        public IActionResult Add(Models.Stock s) //OBJ Are not allowed in url path
        {   
            Stock stock = new Stock();
            stock.StockId = s.StockId; //mapping
            stock.Name = s.Name;
            stock.Quantity  = s.Quantity;
            repository.AddStock(stock);
            return RedirectToAction("GetStock");
        }
        
        //MVCmodel(data) not supported for repo call, DALModel(empty)

        //public void a(int b) ==> a(20) b=20

        //int a, int b
        //int temp = a;
        //a=b;
        //b=temp

        //data(validation)--dal(validatiom)--service(val)--presentation(val)

        public IActionResult GetDetailsById(int stockId)
        {
          Stock s=  repository.GetStockById(stockId);
          return View(s);
        }

        public IActionResult UpdateStock(int sid ) 
        {
            Stock s = repository.GetStockById(sid);
            return View(s);
        }

        [HttpPost]
        public IActionResult UpdateStock(Stock stock)
        {
           Stock s = repository.Update(stock);
           return RedirectToAction("GetStock");
           
        }

        public IActionResult Delete(int sId)
        {
            Stock s= repository.GetStockById(sId);
            repository.Delete(sId);
            return View(s);
        }
         
    
    
    }
}

