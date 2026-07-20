namespace StudentLibrary.Models
{
    public class order
    {
        public int orderID { get; set; }

        int BookID { get; set; }

        Double TotalAmount { get; set; }

        DateTime OrderDate { get; set; }

        String? Staus {  get; set; }

    }
}
