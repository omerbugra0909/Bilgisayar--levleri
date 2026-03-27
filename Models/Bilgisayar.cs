using System.ComponentModel.DataAnnotations;

namespace Bilgisayarİşlevleri.Models
{
    public class Bilgisayar
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ad")]
        public string Ad { get; set; }

        [Required]
        [Display(Name = "RAM")]
        public string Ram { get; set; }

        [Required]
        [Display(Name = "CPU")]
        public string Cpu { get; set; }

        [Required]
        [Display(Name = "GPU")]
        public string Gpu { get; set; }

        [Required]
        [Display(Name = "Disk")]
        public string Disk { get; set; }

        [Display(Name = "Anakart")]
        public string Anakart { get; set; }

        [Display(Name = "Güç Kaynağı")]
        public string GucKaynagi { get; set; }

        [Display(Name = "Kasa")]
        public string Kasa { get; set; }

        [Required]
        [Display(Name = "Fiyat")]
        [DataType(DataType.Currency)]
        public decimal Fiyat { get; set; }
    }
}