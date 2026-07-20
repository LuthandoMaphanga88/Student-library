namespace StudentLibrary.Models
{
    public class order
    {
        int orderID { get; set; }

        int BookID { get; set; }

        Double TotalAmount { get; set; }

        int OrderDate { get; set; }

        String? Staus {  get; set; }

    }
}
