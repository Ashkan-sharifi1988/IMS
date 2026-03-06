
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ImageService.Models
{
public class ImageType
{
    [Key]
    public int ImageTypeID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    public ICollection<Image> Images { get; set; } // Navigation Property
}
}