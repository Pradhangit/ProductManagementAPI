using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.DTOs;
using ProductManagement.Repository.Interfaces;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        private readonly JwtService _jwtService;



        public AuthController(IUserRepository userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }



        [HttpPost]
        public IActionResult Register(RegisterDTO registerDTO)
        {

            int id = _userRepository.Register(registerDTO);


            return Ok(new
            {
                Message = "User Registered",
                UserId = id
            });

        }




        [HttpPost]
        public IActionResult Login(LoginDTO loginDTO)
        {

            var user = _userRepository.Login(loginDTO);

            if (user == null)
            {
                return Unauthorized(
                    "Invalid Username or Password"
                );
            }

            string token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                Token = token
            });

        }

    }
}
