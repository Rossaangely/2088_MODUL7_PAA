using System.ComponentModel.DataAnnotations;

namespace SiakadKeuanganApi.Models
{
    public class Keuangan
    {
        [Key]
        public int Id { get; set; }

        public string MahasiswaId { get; set; } = string.Empty;

        public decimal NilaiUkt { get; set; }

        public string StatusTagihan { get; set; } = "Belum Lunas";

        public decimal TotalBayar { get; set; } = 0;

        public string RiwayatPembayaran { get; set; } = string.Empty;
    }
}