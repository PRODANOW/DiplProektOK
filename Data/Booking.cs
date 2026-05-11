using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ASPzaMastilo.Data
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Моля, изберете дата и час.")]
        [Display(Name = "Дата на резервация")]
        public DateTime DateRegister { get; set; }

        [Display(Name = "Днешна дата")]
        public DateTime CreateOn { get; set; }

        // Връзка към модела на татуировката
        [Display(Name = "Модел на татуировка")]
        public int? TattooModelId { get; set; }

        [Display(Name = "Предпочитания и вкус")]
        public string? Notes { get; set; }

        //[Display(Name = "Предпочитан размер")]
        //public string? SuggestedSize { get; set; } // Малка, Средна, Голяма

        [Display(Name = "Предпочитана част от тялото")]
        public string? BodyPart { get; set; } // Къде ще бъде татуировката

        [ForeignKey("TattooModelId")]
        public virtual TattooModel TattooModel { get; set; }

        // Връзка към клиента (потребителя)
        public string ClientId { get; set; }

        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }
    }
}
