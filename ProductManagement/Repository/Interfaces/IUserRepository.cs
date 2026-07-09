using ProductManagement.DTOs;
using ProductManagement.Models;

namespace ProductManagement.Repository.Interfaces
{
    public interface IUserRepository
    {
        int Register(RegisterDTO registerDTO);

        User5362? Login(LoginDTO loginDTO);
    }
}
