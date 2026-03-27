using Bilgisayarİşlevleri.Models;
using System.Collections.Generic;
using System.Linq;

namespace Bilgisayarİşlevleri.Data
{
    public static class BilgisayarRepository
    {
        private static readonly List<Bilgisayar> _bilgisayarlar = new List<Bilgisayar>
        {
            new Bilgisayar { Id = 1, Ad = "Test", Ram = "24 GB 5600 MHz", Cpu = "Intel Core i7-12700K", Gpu = "NVIDIA RTX 3080", Disk = "1TB SSD", Anakart = "ASUS ROG Strix Z690-E", GucKaynagi = "750W", Kasa = "Corsair 4000D Airflow", Fiyat = 5000m },
            new Bilgisayar { Id = 2, Ad = "Test2", Ram = "16 GB 3200 MHz", Cpu = "AMD Ryzen 5 5600X", Gpu = "NVIDIA RTX 3060", Disk = "512GB SSD", Anakart = "MSI B550 Tomahawk", GucKaynagi = "650W", Kasa = "NZXT H510", Fiyat = 8000m },
            new Bilgisayar { Id = 3, Ad = "Test3", Ram = "32 GB 3600 MHz", Cpu = "Intel Core i9-12900K", Gpu = "NVIDIA RTX 3090", Disk = "2TB SSD", Anakart = "ASUS ROG Maximus Z690 Hero", GucKaynagi = "850W", Kasa = "Lian Li PC-O11 Dynamic", Fiyat = 15000m },
            new Bilgisayar { Id = 4, Ad = "Test4", Ram = "16 GB 3200 MHz", Cpu = "AMD Ryzen 7 5800X", Gpu = "NVIDIA RTX 3070", Disk = "1TB SSD", Anakart = "MSI B550 Gaming Edge WiFi", GucKaynagi = "750W", Kasa = "Fractal Design Meshify C", Fiyat = 10000m },
            new Bilgisayar { Id = 5, Ad = "Test5", Ram = "8 GB 2666 MHz", Cpu = "Intel Core i5-10400F", Gpu = "NVIDIA GTX 1660 Super", Disk = "256GB SSD", Anakart = "ASUS TUF Gaming B460M-PLUS", GucKaynagi = "500W", Kasa = "Cooler Master MasterBox Q300L", Fiyat = 3000m },
            new Bilgisayar { Id = 6, Ad = "Oyun Canavarı", Ram = "64 GB 5600 MHz", Cpu = "AMD Ryzen 9 7950X", Gpu = "NVIDIA RTX 4090", Disk = "2TB NVMe", Anakart = "ASUS ROG Crosshair X670E", GucKaynagi = "1000W", Kasa = "Phanteks Enthoo Elite", Fiyat = 25000m },
            new Bilgisayar { Id = 7, Ad = "Prodüksiyon", Ram = "48 GB 5200 MHz", Cpu = "Intel Core i9-13900K", Gpu = "NVIDIA RTX 4080", Disk = "2TB NVMe + 4TB HDD", Anakart = "MSI MEG Z790", GucKaynagi = "850W", Kasa = "NZXT H710", Fiyat = 20000m },
            new Bilgisayar { Id = 8, Ad = "Ofis" , Ram = "16 GB 3200 MHz", Cpu = "Intel Core i5-12400", Gpu = "Intel UHD 730", Disk = "512GB SSD", Anakart = "Gigabyte B660M", GucKaynagi = "550W", Kasa = "Fractal Design Define 7", Fiyat = 4000m },
            new Bilgisayar { Id = 9, Ad = "Yayıncı", Ram = "32 GB 3600 MHz", Cpu = "AMD Ryzen 7 7700X", Gpu = "NVIDIA RTX 4070", Disk = "1TB NVMe", Anakart = "ASUS TUF B650-Plus", GucKaynagi = "750W", Kasa = "Corsair iCUE 4000X", Fiyat = 18000m },
            new Bilgisayar { Id = 10, Ad = "Taşınabilir", Ram = "16 GB 3200 MHz", Cpu = "Intel Core i7-13700", Gpu = "NVIDIA RTX 4060", Disk = "1TB SSD", Anakart = "ASUS Prime Z790-A", GucKaynagi = "650W", Kasa = "Cooler Master MasterBox NR600", Fiyat = 12000m }
        };

        public static IEnumerable<Bilgisayar> GetAll() => _bilgisayarlar;

        public static Bilgisayar? GetById(int id) => _bilgisayarlar.FirstOrDefault(x => x.Id == id);

        public static Bilgisayar Add(Bilgisayar model)
        {
            model.Id = _bilgisayarlar.Any() ? _bilgisayarlar.Max(x => x.Id) + 1 : 1;
            _bilgisayarlar.Add(model);
            return model;
        }

        public static bool Update(int id, Bilgisayar model)
        {
            var existing = GetById(id);
            if (existing == null) return false;

            existing.Ad = model.Ad;
            existing.Ram = model.Ram;
            existing.Cpu = model.Cpu;
            existing.Gpu = model.Gpu;
            existing.Disk = model.Disk;
            existing.Anakart = model.Anakart;
            existing.GucKaynagi = model.GucKaynagi;
            existing.Kasa = model.Kasa;
            existing.Fiyat = model.Fiyat;

            return true;
        }

        public static bool Remove(int id)
        {
            var existing = GetById(id);
            if (existing == null) return false;
            return _bilgisayarlar.Remove(existing);
        }
    }
}