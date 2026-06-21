using Entities;
using FluentAssertions;
using Moq;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTOs;
using Services;
using AutoFixture;


namespace Tests
{
    public class StockServiceTest
    {
        private readonly Mock<ISellOrderRepository> _sellOrderMock;
        private readonly Mock<IBuyOrderRepository> _buyOrderMock;
        private readonly Fixture _fixture;
        private readonly StocksService _stockService;
        public StockServiceTest() {
            _sellOrderMock = new Mock<ISellOrderRepository>();
            _buyOrderMock = new Mock<IBuyOrderRepository>();
            _fixture = new Fixture();

            ISellOrderRepository sellOrderRepository = _sellOrderMock.Object;
            IBuyOrderRepository buyOrderRepository = _buyOrderMock.Object;
            _stockService = new StocksService(sellOrderRepository,buyOrderRepository);
        }


        #region CreateBuyOrder
        [Fact]
        public async void  CreateBuyOrder_NullBuyOrderRequest()
        {
            BuyOrderRequest request = null;

            Func<Task> action = (async () =>
            {
              await  _stockService.CreateBuyOrder(request);
            });

            await action.Should().ThrowAsync<ArgumentNullException>();
        }
        [Fact]
        public async void CreateBuyOrder_QuantityZero()
        {
            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.Quantity, 0).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);
            
            });

            await action.Should().ThrowAsync<ArgumentException>();

        }
        [Fact]
        public async void CreateBuyOrder_Quantity100001()
        {
            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.Quantity, 100001).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }

        [Fact]
        public async void CreateBuyOrder_PriceZero()
        {
            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.Price, 0).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }

        [Fact]
        public async void CreateBuyOrder_Price10001()
        {
            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.Price, 10001).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }

        [Fact]
        public async void CreateBuyOrder_NullStockSymbol()
        {

            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.StockSymbol, null as string).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }
        [Fact]
        public async void CreateBuyOrder_WrongDate()
        {

            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.DateAndTimeOfOrder, DateTime.MinValue).Create();


            Func<Task> action = (async () => {
                await _stockService.CreateBuyOrder(request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }
        [Fact]
        public async void CreateBuyOrder_ProperDetails()
        {
            BuyOrderRequest request = _fixture.Build<BuyOrderRequest>().With(temp => temp.DateAndTimeOfOrder, DateTime.Now).With(temp => temp.Price, 30).With(temp => temp.Quantity, 30).Create();

            BuyOrder buyOrder = request.ToBuyOrder();
             _buyOrderMock.Setup(temp => temp.AddBuyOrder(It.IsAny<BuyOrder>())).ReturnsAsync(buyOrder);

            BuyOrderResponse expected = buyOrder.ToBuyOrderResponse();
           BuyOrderResponse buyOrderResponse = await _stockService.CreateBuyOrder(request);
            expected.BuyOrderId = buyOrderResponse.BuyOrderId;

            buyOrderResponse.Should().BeEquivalentTo(expected);
            

        }




        #endregion


        #region CreateSellOrder
        [Fact]
        public async Task CreateSellOrder_NullSellOrderRequest()
        {
            SellOrderRequest request = null;

            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_QuantityZero()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Now,
                Quantity = 0,
                Price = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_Quantity100001()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Now,
                Quantity = 100001,
                Price = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_PriceZero()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Now,
                Quantity = 30,
                Price = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_Price10001()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Now,
                Quantity = 30,
                Price = 10001
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_NullStockSymbol()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = null,
                DateAndTimeOfOrder = DateTime.Now,
                Quantity = 30,
                Price = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_WrongDate()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Parse("1999-12-31"),
                Quantity = 30,
                Price = 10
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _stockService.CreateSellOrder(request));
        }

        [Fact]
        public async Task CreateSellOrder_ProperDetails()
        {
            SellOrderRequest request = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };

            SellOrderResponse response =
                await _stockService.CreateSellOrder(request);

            Assert.NotEqual(Guid.Empty, response.SellOrderId);
        }
        #endregion

        #region GetAllSellOrders

        [Fact]
        public async Task GetAllSellOrders_EmptyList()
        {
            var request = await _stockService.GetSellOrders();
            Assert.Empty(request);
        }


        [Fact]
        public async Task GetAllSellOrders_ProperList()
        {
            SellOrderRequest request1 = new SellOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };

            SellOrderRequest request2 = new SellOrderRequest()
            {
                StockName = "C",
                StockSymbol = "D",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };

            SellOrderRequest request3 = new SellOrderRequest()
            {
                StockName = "E",
                StockSymbol = "F",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };

            List<SellOrderRequest> sellOrderRequests = new()
    {
        request1, request2, request3
    };

            List<SellOrderResponse> sellOrderResponses_from_add = new();

            foreach (SellOrderRequest sellOrderRequest in sellOrderRequests)
            {
                var sellOrderResponse =
                    await _stockService.CreateSellOrder(sellOrderRequest);

                sellOrderResponses_from_add.Add(sellOrderResponse);
            }

            List<SellOrderResponse> sellOrderResponses_from_get =
                await _stockService.GetSellOrders();

            foreach (var sellOrderGet in sellOrderResponses_from_get)
            {
                Assert.Contains(sellOrderGet, sellOrderResponses_from_add);
            }
        }



        #endregion

        #region GetAllBuyOrders

        [Fact]
        public async Task GetAllBuyOrders_EmptyList()
        {
            var request = await _stockService.GetBuyOrders();
            Assert.Empty(request);
        }

        [Fact]
        public async Task GetAllBuyOrders_ProperList()
        {
            BuyOrderRequest request1 = new BuyOrderRequest()
            {
                StockName = "A",
                StockSymbol = "B",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };
            BuyOrderRequest request2 = new BuyOrderRequest()
            {
                StockName = "C",
                StockSymbol = "D",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };

            BuyOrderRequest request3 = new BuyOrderRequest()
            {
                StockName = "E",
                StockSymbol = "F",
                DateAndTimeOfOrder = DateTime.Parse("2002-12-31"),
                Quantity = 30,
                Price = 10
            };
            List<BuyOrderRequest> buyOrderRequests = new List<BuyOrderRequest>()
            {
                request1, request2, request3
            };


            List<BuyOrderResponse> buyOrderResponses_from_add = new List<BuyOrderResponse>();

            foreach (BuyOrderRequest buyOrderRequest in buyOrderRequests)
            {

                var buyOrderResponse = await _stockService.CreateBuyOrder(buyOrderRequest);
                buyOrderResponses_from_add.Add(buyOrderResponse);
            }
            List<BuyOrderResponse> buyOrderResponses_from_get = await _stockService.GetBuyOrders();

            foreach (var buyOrderGet in buyOrderResponses_from_get)
            {
                Assert.Contains(buyOrderGet, buyOrderResponses_from_add);

            }
        }

        #endregion


    }
}