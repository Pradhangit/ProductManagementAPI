using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.DTOs;
using ProductManagement.Repository.Interfaces;

namespace ProductManagement.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repository;



        public ProductController(
            IProductRepository repository)
        {
            _repository = repository;
        }




        // Admin Only

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Insert(ProductDTO productDTO)
        {

            int id = _repository.Insert(productDTO);



            return Ok(new
            {
                Message = "Product Added",
                ProductId = id
            });

        }





        // Admin + User
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetProducts()
        {

            var data = _repository.GetProducts();

            return Ok(data);
        }
    }
}
