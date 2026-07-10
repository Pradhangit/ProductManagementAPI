namespace ProductManagement.DTOs
{
    public class RegisterDTO
    {
        public string UserName { get; set; } = string.Empty;

        public string? Password { get; set; }

        public string? FullName { get; set; }

        public int RoleId { get; set; }
    }
}
