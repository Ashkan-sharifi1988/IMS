using System;
using System.ComponentModel.DataAnnotations;

namespace UserService.Dtos
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        [RegularExpression("Admin|Doctor|Patient|Radiologist", ErrorMessage = "Invalid role.")]
        public string Role { get; set; } // Role determines the prefix of UserCode

        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string? FirstName { get; set; }

       
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string? LastName { get; set; }

     
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime? BirthDate { get; set; }

       
        [RegularExpression("Male|Female|Other", ErrorMessage = "Gender must be 'Male', 'Female', or 'Other'.")]
        public string? Gender { get; set; }

        [RegularExpression("A|B|AB|O|A\\+|A-|B\\+|B-|AB\\+|AB-|O\\+|O-", ErrorMessage = "Invalid blood type.")]
        public string? BloodType { get; set; }

        
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? PhoneNumber { get; set; }

       
        [StringLength(10, ErrorMessage = "Postcode cannot exceed 10 characters.")]
        public string? Postcode { get; set; }

        
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string? Address { get; set; }
    }
}
