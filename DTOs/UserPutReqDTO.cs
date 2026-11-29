namespace OrderManagementAPI.DTOs
{
    public class UserPutReqDTO
    {
        public int UserId { get; set; }
        public string? Address { get; set; }
        public string? Department { get; set; }
        public string? LicencePlate { get; set; }
    }
}
