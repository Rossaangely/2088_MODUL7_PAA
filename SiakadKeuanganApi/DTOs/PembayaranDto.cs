namespace SiakadKeuanganApi.DTOs
{
    public class PembayaranDto
    {
        public decimal JumlahBayar { get; set; }

        public string Keterangan { get; set; } = string.Empty;
    }
}