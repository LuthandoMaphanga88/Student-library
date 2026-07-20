namespace StudentLibrary.Models
{
    public class Payment
    {
      public int OrderID { get; set; }
      
      public int PaymentID { get;set; }

      public string CustomerID { get;set; }
      public string Status { get;set; }
      public DateTime PaymentDate { get;set; }

    }
}
