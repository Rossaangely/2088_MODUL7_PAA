using Newtonsoft.Json.Linq;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Services
{
    public class SyncService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;

        public SyncService(HttpClient httpClient, AppDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task SyncMahasiswaAsync()
        {
            var response = await _httpClient.GetStringAsync(
                "https://mahasiswa-api-psi.vercel.app/api/mahasiswa"
            );

            var json = JObject.Parse(response);
            var dataMahasiswa = json["data"];

            if (dataMahasiswa == null)
                return;

            foreach (var item in dataMahasiswa)
            {
                string nim = item["_id"]?.ToString() ?? "";

                bool sudahAda = _context.Mahasiswas.Any(x => x.Nim == nim);

                if (!sudahAda)
                {
                    var mataKuliahArray = item["mataKuliah"] as JArray;

                    var mahasiswa = new Mahasiswa
                    {
                        Nim = nim,
                        Nama = item["nama"]?.ToString() ?? "",
                        ProgramStudi = item["programStudi"]?.ToString() ?? "",
                        StatusAkademik = item["statusAkademik"]?.ToString() ?? "",
                        MataKuliah = mataKuliahArray != null
                            ? string.Join(", ", mataKuliahArray.Select(x => x.ToString()))
                            : ""
                    };

                    _context.Mahasiswas.Add(mahasiswa);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}