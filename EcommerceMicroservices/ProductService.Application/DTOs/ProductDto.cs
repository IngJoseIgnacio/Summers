using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductService.Application.DTOs
{
    public record ProductDto(
        int Id,
        string Name,
        string Description,
        decimal Price,
        int Stock,
        DateTime CreatedAt,
        DateTime UpdatedAt);

    public record CreateProductDto(
        string Name,
        string Description,
        decimal Price,
        int Stock);

    public record UpdateProductDto(
        string Name,
        string Description,
        decimal Price,
        int Stock);
}
