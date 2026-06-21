using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTOs;
using StockPriceFinnhub.Models;
using System.Text.Json;

namespace StockPriceFinnhub.Controllers
{
    [Route("~/[controller]")]
    public class TradeController : Controller
    {

        private readonly IFinnhubService _finnhubService;
        private readonly IStocksService _stocksService;
        private readonly TradingOptions _tradingOptions;

        public TradeController(
            IFinnhubService finnhubService,
            IStocksService stocksService,
            IOptions<TradingOptions> tradingOptions)
        {
            _finnhubService = finnhubService;
            _stocksService = stocksService;
            _tradingOptions = tradingOptions.Value;
        }

        private async Task<StockTrade> CreateStockTradeAsync()
        {
            string symbol = string.IsNullOrWhiteSpace(_tradingOptions.DefaultStockSymbol)
                ? "MSFT"
                : _tradingOptions.DefaultStockSymbol;


            Dictionary<string, object>? companyProfileDictionary =
                await _finnhubService.GetCompanyProfile(symbol);

            Dictionary<string, object>? stockQuoteDictionary =
                await _finnhubService.GetStockPriceQuote(symbol);


            StockTrade stockTrade = new StockTrade
            {
                StockSymbol = symbol,
                Quantity = 0
            };


            if (companyProfileDictionary != null &&
                stockQuoteDictionary != null &&
                companyProfileDictionary.ContainsKey("ticker") &&
                companyProfileDictionary.ContainsKey("name") &&
                stockQuoteDictionary.ContainsKey("c"))
            {
                stockTrade.StockSymbol = Convert.ToString(companyProfileDictionary["ticker"]);
                stockTrade.StockName = Convert.ToString(companyProfileDictionary["name"]);
                stockTrade.Price = ((JsonElement)stockQuoteDictionary["c"]).GetDouble();
            }

            return stockTrade;
        }

        [Route("/")]
        [Route("[action]")]
        public async Task<IActionResult> Index()
        {
            StockTrade stockTrade = await CreateStockTradeAsync();



            return View(stockTrade);
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> BuyOrder(BuyOrderRequest buyOrderRequest)
        {

            buyOrderRequest.DateAndTimeOfOrder = DateTime.Now;
            ModelState.Clear();
            TryValidateModel(buyOrderRequest);
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(e => e.Errors).Select(e => e.ErrorMessage).ToList();
                StockTrade stockTrade = await CreateStockTradeAsync();
                return View("Index", stockTrade);
            }
            BuyOrderResponse buyOrderResponse = await _stocksService.CreateBuyOrder(buyOrderRequest);

            return RedirectToAction(nameof(Orders));
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> SellOrder(SellOrderRequest sellOrderRequest)
        {
            sellOrderRequest.DateAndTimeOfOrder = DateTime.Now;
            ModelState.Clear();
            TryValidateModel(sellOrderRequest);
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(e => e.Errors).Select(e => e.ErrorMessage);
                StockTrade stockTrade = await CreateStockTradeAsync();
                return View("Index", stockTrade);
            }

            SellOrderResponse sellOrderResponse = await _stocksService.CreateSellOrder(sellOrderRequest);

            return RedirectToAction(nameof(Orders));
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> Orders()
        {
            List<SellOrderResponse> sellOrders = await _stocksService.GetSellOrders();
            List<BuyOrderResponse> buyOrders = await _stocksService.GetBuyOrders();

            Orders orders = new Orders() { sellOrders = sellOrders, buyOrders = buyOrders };

            return View(orders);
        }
        [Route("[action]")]
        public async Task<IActionResult> OrdersPDF()
        {
            List<SellOrderResponse> sellOrders = await _stocksService.GetSellOrders();
            List<BuyOrderResponse> buyOrders = await _stocksService.GetBuyOrders();
            var buyOrdersList = buyOrders.Select(b => new OrderViewModel
            {
                DateAndTime = b.DateAndTimeOfOrder,
                Stock = b.StockName,
                OrderType = "Buy Order",
                Quantity = b.Quantity,
                Price = b.Price,
                TradeAmount = b.Quantity * b.Price
            });

            var sellOrdersList = sellOrders.Select(s => new OrderViewModel
            {

                DateAndTime = s.DateAndTimeOfOrder,
                Stock = s.StockName,
                OrderType = "Sell Order",
                Quantity = s.Quantity,
                Price = s.Price,
                TradeAmount = s.Quantity * s.Price
            });
            var allOrders = buyOrdersList.Concat(sellOrdersList);
            allOrders = allOrders.OrderByDescending(o => o.DateAndTime);
            return new ViewAsPdf("OrdersPDF", allOrders, ViewData)
            {
                PageMargins = new Rotativa.AspNetCore.Options.Margins() { Top = 20, Bottom = 20, Left = 20, Right = 20 }
            };
        
            


        }
    }
}
