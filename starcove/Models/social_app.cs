namespace starcove.Models
{
    public class social_app
    {
        public int id {  get; set; }
        public string name { get; set; } = string.Empty;
        public List<contact> contacts { get; set; } = new List<contact>();
    }
}
