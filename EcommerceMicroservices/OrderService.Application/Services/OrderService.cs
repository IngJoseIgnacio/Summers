using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;

namespace OrderService.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IProductServiceClient _productServiceClient;

        public OrderService(IRepository<Order> orderRepository, IProductServiceClient productServiceClient)
        {
            _orderRepository = orderRepository;
            _productServiceClient = productServiceClient;
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order == null ? null : MapToDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(MapToDto);
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            // Validate products and calculate total
            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in createOrderDto.Items)
            {
                var product = await _productServiceClient.GetProductByIdAsync(item.ProductId);
                if (product == null)
                    throw new ArgumentException($"Product {item.ProductId} not found");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

                var itemTotal = product.Price * item.Quantity;
                totalAmount += itemTotal;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            var order = new Order
            {
                CustomerId = createOrderDto.CustomerId,
                Status = OrderStatus.Pending,
                TotalAmount = totalAmount,
                OrderDate = DateTime.UtcNow,
                Items = orderItems
            };

            await _orderRepository.AddAsync(order);
            return MapToDto(order);
        }

        public async Task<OrderDto?> UpdateOrderStatusAsync(int id, OrderStatus status)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return null;

            order.Status = status;
            await _orderRepository.UpdateAsync(order);
            return MapToDto(order);
        }

        private static OrderDto MapToDto(Order order) => new(
            order.Id,
            order.CustomerId,
            order.Status,
            order.TotalAmount,
            order.OrderDate,
            order.Items.Select(oi => new OrderItemDto(oi.ProductId, oi.Quantity, oi.UnitPrice)).ToList());
    }
}
