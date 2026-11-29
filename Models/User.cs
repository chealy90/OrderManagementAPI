namespace OrderManagementAPI.Models
{
    public class User
    {
        //public 
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; } = "user";
        public string? Address { get; set; }
        public string? Department { get; set; }
        public string? LicencePlate { get; set; }


        //private
        public string Password { get; set; }

        public User() { }

        public User(string username, string password, string role)
        {
            this.Username = username;
            this.Password = password;
            this.Role = role;
            //TODO: hash password
        }
        
    }
}
