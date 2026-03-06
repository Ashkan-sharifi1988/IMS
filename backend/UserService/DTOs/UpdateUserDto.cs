namespace UserService.Dtos
{
    public class UpdateUserDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Password { get; set; } 
         public string Role { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Gender { get; set; }
        public string? BloodType { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Postcode { get; set; }
        public string? Address { get; set; }
    }
}
