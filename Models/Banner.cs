using System.ComponentModel.DataAnnotations;

namespace AdBannerAPI.Models
{
    /// <summary>
    /// Рекламный баннер
    /// </summary>
    public class Banner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название баннера обязательно")]
        public string Name { get; set; } = "";

        [Url(ErrorMessage = "Неверный URL изображения")]
        public string ImageUrl { get; set; } = "";

        [Url(ErrorMessage = "Неверный URL ссылки")]
        public string ClickUrl { get; set; } = "";

        [Range(100, 2000, ErrorMessage = "Ширина должна быть от 100 до 2000 пикселей")]
        public int Width { get; set; }

        [Range(100, 2000, ErrorMessage = "Высота должна быть от 100 до 2000 пикселей")]
        public int Height { get; set; }

        public int Views { get; set; } = 0;
        public int Clicks { get; set; } = 0;

        // Внешний ключ
        public int CampaignId { get; set; }

        // Навигационное свойство
        public Campaign Campaign { get; set; } = null!;
    }
}