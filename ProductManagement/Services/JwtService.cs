using Microsoft.IdentityModel.Tokens;
using ProductManagement.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProductManagement.Services
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;


        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public string GenerateToken(User5362 user)
        {

            string roleName = user.RoleId == 1
                ? "Admin"
                : "User";


            var claims = new[]
            {
                new Claim(
                    ClaimTypes.Name,
                    user.UserName
                ),


                new Claim(
                    ClaimTypes.Role,
                    roleName
                ),


                new Claim(
                    "RoleId",
                    user.RoleId.ToString()
                )
            };



            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );


            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );



            var token = new JwtSecurityToken(

                issuer:
                _configuration["Jwt:Issuer"],


                audience:
                _configuration["Jwt:Audience"],


                claims: claims,


                expires:
                DateTime.Now.AddHours(2),


                signingCredentials:
                credentials
            );



            return new JwtSecurityTokenHandler()
                .WriteToken(token);

        }
    }
}