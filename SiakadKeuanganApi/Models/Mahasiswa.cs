using System.ComponentModel.DataAnnotations;

namespace SiakadKeuanganApi.Models
{
    public class Mahasiswa
    {
        [Key]
        public int Id { get; set; }

        public string Nim { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string ProgramStudi { get; set; } = string.Empty;
        public string MataKuliah { get; set; } = string.Empty;
        public string StatusAkademik { get; set; } = string.Empty;
    }
}