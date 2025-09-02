using OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Application.DTOs
{
    public record OrderDto(
        int Id,
        string CustomerId,
        OrderStatus Status,
        decimal TotalAmount,
        DateTime OrderDate,
        List<OrderItemDto> Items);

    public record OrderItemDto(
        int ProductId,
        int Quantity,
        decimal UnitPrice);

    public record CreateOrderDto(
        string CustomerId,
        List<CreateOrderItemDto> Items);

    public record CreateOrderItemDto(
        int ProductId,
        int Quantity);

    public record UpdateOrderStatusDto(OrderStatus Status);
}
