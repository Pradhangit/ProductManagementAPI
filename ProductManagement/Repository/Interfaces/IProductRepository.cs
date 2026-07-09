using ProductManagement.DTOs;
using ProductManagement.Models;

namespace ProductManagement.Repository.Interfaces
{
    public interface IProductRepository
    {
        int Insert(ProductDTO productDTO);
        List<Product5362> GetProducts();
    }
}
