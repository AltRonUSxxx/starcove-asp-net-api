namespace starcove.Models
{
    public class contact
    {
        public int id {  get; set; }
        public relation relation { get; set; } = null!;
        public social_app social_app { get; set; } = null!;
        public string content { get; set; } = string.Empty;
    }
}
