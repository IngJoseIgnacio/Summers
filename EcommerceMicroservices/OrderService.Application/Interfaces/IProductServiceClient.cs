using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Application.Interfaces
{
    public interface IProductServiceClient
    {
        Task<ProductInfoDto?> GetProductByIdAsync(int productId);
    }

    public record ProductInfoDto(int Id, string Name, decimal Price, int Stock);
}
