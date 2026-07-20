using System.ComponentModel.DataAnnotations;

namespace StudentLibrary.Models
{
    public class Books
    {
        int Id { get; set; }
        [Required]
        string Course { get; set; }
        [Required]
        string BookName { get; set; }

        bool? isAvaible { get; set; }

        int Price { get; set; }

        string Condition { get; set; }


        public int PriceId { get; set; }
    }
}
