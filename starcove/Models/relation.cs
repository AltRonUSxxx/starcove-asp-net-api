namespace starcove.Models
{
    public class relation
    {
        public int id { get; set; }
        public string from { get; set; } = string.Empty;
        public string first_name { get; set; } = string.Empty;
        public string last_name { get; set; } = string.Empty;
        public string surname { get; set; } = string.Empty;
        public DateOnly birthday { get; set; } = DateOnly.MinValue;
        public string temper {  get; set; } = string.Empty;
        public string attitude {  get; set; } = string.Empty;
        public List<backend> backends { get; set; } = new List<backend>();
        public List<contact> contacts { get; set; } = new List<contact>();
        public List<memory> memories { get; set; } = new List<memory>();
        public List<fact> facts { get; set; } = new List<fact>();
    }
}
