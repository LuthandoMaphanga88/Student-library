namespace StudentLibrary.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }

        public string SenderId { get; set; }
        public string ApplicationUser_Sender { get; set; }

        public string ReceiverId { get; set; }
        public string ApplicationUser_Receiver { get; set; }
    }
}