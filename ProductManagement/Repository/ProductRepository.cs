using Dapper;
using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repository.Interfaces;
using System.Data;


namespace ProductManagement.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly DapperContext _context;


        public ProductRepository(DapperContext context)
        {
            _context = context;
        }



        public int Insert(ProductDTO productDTO)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "INSERT");
            param.Add("@ProductName", productDTO.ProductName);
            param.Add("@CreatedDate", DateTime.Now);

            using var connection = _context.CreateConnection();

            return connection.QuerySingle<int>(
                "sp_ProductManagement5362",
                param,
                commandType: CommandType.StoredProcedure
            );

        }



        public List<Product5362> GetProducts()
        {

            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "GET");

            using var connection = _context.CreateConnection();

            return connection.Query<Product5362>(
                "sp_ProductManagement5362",
                param,
                commandType: CommandType.StoredProcedure
            ).ToList();

        }


    }
}