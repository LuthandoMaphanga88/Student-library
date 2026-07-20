using System.ComponentModel.DataAnnotations;

namespace StudentLibrary.Models
{
    public class User
    {
        int UserId { get; set; }
        
        [Required]

        public int phoneNumber { get; set; }
    } 
}

