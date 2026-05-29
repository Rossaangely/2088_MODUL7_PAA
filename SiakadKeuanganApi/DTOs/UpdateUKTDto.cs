namespace SiakadKeuanganApi.DTOs
{
    public class UpdateUKTDto
    {
        public decimal NilaiUkt { get; set; }

        public string StatusTagihan { get; set; } = string.Empty;
    }
}