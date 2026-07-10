using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repository.Interfaces;
using System.Data;


namespace ProductManagement.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public int Insert(ProductDTO productDTO)
        {
            Product5362 product = new Product5362
            {
                ProductName = productDTO.ProductName,
                CreatedDate = DateTime.Now
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return product.ProductId;
        }

        public List<Product5362> GetProducts()
        {
            return _context.Products.ToList();
        }

    }
}