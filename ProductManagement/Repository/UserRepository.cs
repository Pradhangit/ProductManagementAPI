using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repository.Interfaces;
using System.Data;


namespace ProductManagement.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }



        public int Register(RegisterDTO registerDTO)
        {

            User5362 user = new User5362
            {

                UserName = registerDTO.UserName,

                Password = registerDTO.Password,

                FullName = registerDTO.FullName,

                RoleId = registerDTO.RoleId,

                CreatedDate = DateTime.Now
            };


            _context.Users.Add(user);

            _context.SaveChanges();


            return user.UserId;
        }


        public User5362? Login(LoginDTO loginDTO)
        {

            return _context.Users
                .FirstOrDefault(x =>
                    x.UserName == loginDTO.UserName
                    &&
                    x.Password == loginDTO.Password
                );

        }
    }
}