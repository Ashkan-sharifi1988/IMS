namespace ReportingService.DTOs
{
    public class UserDTO
    {
        public long Id { get; set; } // Unique identifier for the user
        public string Username { get; set; } // Username
        public string Email { get; set; } // Email Address
        
        public string UserCode { get; set; } // Unique User Code
        public string Role { get; set; } // User Role (e.g., Patient, Admin)
        public string FirstName { get; set; } // First Name
        public string LastName { get; set; } // Last Name
        public DateTime? BirthDate { get; set; } // Birth Date
        public string Gender { get; set; } // Gender
        public string BloodType { get; set; } // Blood Type
        public string PhoneNumber { get; set; } // Phone Number
        public string Postcode { get; set; } // Postal Code
        public string Address { get; set; } // Address
    }
}
