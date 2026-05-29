using Microsoft.AspNetCore.Mvc;
using SiakadKeuanganApi.Services;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SyncController : ControllerBase
    {
        private readonly SyncService _syncService;

        public SyncController(SyncService syncService)
        {
            _syncService = syncService;
        }

        [HttpPost("mahasiswa")]
        public async Task<IActionResult> SyncMahasiswa()
        {
            await _syncService.SyncMahasiswaAsync();

            return Ok(new
            {
                message = "Data mahasiswa berhasil disinkronisasi"
            });
        }
    }
}