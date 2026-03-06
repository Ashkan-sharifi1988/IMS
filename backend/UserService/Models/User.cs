using System;
using System.ComponentModel.DataAnnotations;

namespace UserService.Models
{
    public class User
    {
        [Key]
        public long Id { get; set; } // Unique identifier for the user

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } // Username (cannot be updated)

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } // User email

        [Required]
        public string PasswordHash { get; set; } // Hashed password

        [Required]
        public string Role { get; set; } // User role (e.g., Patient, Admin)

        [Required]
        public string UserCode { get; set; } // Unique code (e.g., P12345 for Patient)

        [MaxLength(50)]
        public string? FirstName { get; set; } // First name

        [MaxLength(50)]
        public string? LastName { get; set; } // Last name

        public DateTime? BirthDate { get; set; } // Birth date

        [MaxLength(10)]
        public string? Gender { get; set; } // Gender (e.g., Male, Female)

        [MaxLength(3)]
        public string? BloodType { get; set; } // Blood type (e.g., A+, O-)

        [MaxLength(15)]
        public string? PhoneNumber { get; set; } // Contact phone number

        [MaxLength(10)]
        public string? Postcode { get; set; } // Postal code

        [MaxLength(200)]
        public string? Address { get; set; } // Address
    }
}
