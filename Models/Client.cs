namespace AdBannerAPI.Models
{
    /// <summary>
    /// Клиент (рекламодатель)
    /// </summary>
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        // Связь: один клиент имеет много кампаний
        public List<Campaign> Campaigns { get; set; } = new();
    }
}