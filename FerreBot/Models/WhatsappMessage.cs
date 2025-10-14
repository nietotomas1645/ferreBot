namespace FerreBot.Models
{
    public class WhatsappMessage
    {
        public string Body { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string MessageSid { get; set; }
    }
}
