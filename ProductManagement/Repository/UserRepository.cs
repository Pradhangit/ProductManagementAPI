using Dapper;
using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;
using ProductManagement.Repository.Interfaces;
using System.Data;


namespace ProductManagement.Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly DapperContext _context;


        public UserRepository(DapperContext context)
        {
            _context = context;
        }



        public int Register(RegisterDTO registerDTO)
        {

            DynamicParameters param = new DynamicParameters();


            param.Add("@Action", "REGISTER");

            param.Add("@UserName", registerDTO.UserName);

            param.Add("@Password", registerDTO.Password);

            param.Add("@FullName", registerDTO.FullName);

            param.Add("@RoleId", registerDTO.RoleId);

            param.Add("@CreatedDate", DateTime.Now);



            using var connection = _context.CreateConnection();


            return connection.QuerySingle<int>(
                "sp_UserManagement5362",
                param,
                commandType: CommandType.StoredProcedure
            );

        }



        public User5362? Login(LoginDTO loginDTO)
        {

            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "LOGIN");
            param.Add("@UserName", loginDTO.UserName);
            param.Add("@Password", loginDTO.Password);

            using var connection = _context.CreateConnection();

            return connection.QueryFirstOrDefault<User5362>("sp_UserManagement5362",param,commandType: CommandType.StoredProcedure);

        }

    }
}