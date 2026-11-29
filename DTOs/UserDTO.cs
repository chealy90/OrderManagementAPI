namespace OrderManagementAPI.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string? Address { get; set; }
        public string? Department { get; set; }
        public string? LicencePlate { get; set; }

    }
}
