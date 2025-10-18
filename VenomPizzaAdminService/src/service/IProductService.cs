using VenomPizzaAdminService.models;

namespace VenomPizzaAdminService.services;

public interface IProductService
{
    Task AddProduct(ProductDto productDto);
    Task UpdateProduct(ProductDto productDto);
    Task DeleteProduct(int id);
}