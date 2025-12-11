using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AdBannerAPI.Models
{
    /// <summary>
    /// Рекламная кампания
    /// </summary>
    public class Campaign
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(100, ErrorMessage = "Название не более 100 символов")]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }

        // Внешний ключ
        public int ClientId { get; set; }

        // Навигационное свойство
        public Client Client { get; set; } = null!;

        // Связь: одна кампания имеет много баннеров
        public List<Banner> Banners { get; set; } = new();
    }
}