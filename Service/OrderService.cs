using ProductOrderApi.Data.Entities;
using ProductOrderApi.Data.Models;
using ProductOrderApi.Data.Repositories;

namespace ProductOrderApi.Service
{
    public class OrderService
    {
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;

        public OrderService(OrderRepository orderRepository, ProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _orderRepository.GetOrdersAsync();
        }

        public async Task<Order?> GetOrder(int id)
        {
            return await _orderRepository.GetOrderAsync(id);
        }

        public async Task<Order> CreateOrder(CreateOrderModel model)
        {
            var orderProducts = new List<OrderProduct>();
            decimal totalPrice = 0m;

            foreach (var item in model.OrderProducts)
            {
                var product = await _productRepository.GetProduct(item.ProductId);
                if (product == null)
                {
                    throw new KeyNotFoundException($"Product {item.ProductId} not found.");
                }

                totalPrice += product.Price * item.Quantity;

                orderProducts.Add(new OrderProduct
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
            }

            var finalOrder = new Order
            {
                TotalPrice = totalPrice,
                OrderDate = DateTime.UtcNow,
                OrderProducts = orderProducts
            };

            return await _orderRepository.CreateOrderAsync(finalOrder);
        }

        public async Task<Order?> UpdateOrder(Order order)
        {
            return await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task<bool> DeleteOrder(int id)
        {
            return await _orderRepository.DeleteOrderAsync(id);
        }
    }
}
