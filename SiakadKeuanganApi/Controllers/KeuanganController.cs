using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.DTOs;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KeuanganController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KeuanganController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Keuangans
                .Select(k => new
                {
                    k.Id,
                    k.MahasiswaId,
                    NamaMahasiswa = _context.Mahasiswas
                        .Where(m => m.Id.ToString() == k.MahasiswaId)
                        .Select(m => m.Nama)
                        .FirstOrDefault(),
                    k.NilaiUkt,
                    k.StatusTagihan,
                    k.TotalBayar,
                    k.RiwayatPembayaran
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("{mahasiswaId}")]
        public async Task<IActionResult> GetByMahasiswaId(string mahasiswaId)
        {
            var data = await _context.Keuangans
                .Where(k => k.MahasiswaId == mahasiswaId)
                .Select(k => new
                {
                    k.Id,
                    k.MahasiswaId,
                    NamaMahasiswa = _context.Mahasiswas
                        .Where(m => m.Id.ToString() == k.MahasiswaId)
                        .Select(m => m.Nama)
                        .FirstOrDefault(),
                    k.NilaiUkt,
                    k.StatusTagihan,
                    k.TotalBayar,
                    k.RiwayatPembayaran
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound("Data keuangan tidak ditemukan");

            return Ok(data);
        }

        [HttpPut("ukt/{mahasiswaId}")]
        public async Task<IActionResult> UpdateUKT(
            string mahasiswaId,
            [FromBody] UpdateUKTDto dto)
        {
            var mahasiswa = await _context.Mahasiswas
                .FirstOrDefaultAsync(m => m.Id.ToString() == mahasiswaId);

            if (mahasiswa == null)
                return NotFound("Mahasiswa tidak ditemukan");

            var data = await _context.Keuangans
                .FirstOrDefaultAsync(x => x.MahasiswaId == mahasiswaId);

            if (data == null)
            {
                data = new Keuangan
                {
                    MahasiswaId = mahasiswaId
                };

                _context.Keuangans.Add(data);
            }

            data.NilaiUkt = dto.NilaiUkt;
            data.StatusTagihan = dto.StatusTagihan;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "UKT berhasil diupdate",
                namaMahasiswa = mahasiswa.Nama
            });
        }

        [HttpPost("bayar/{mahasiswaId}")]
        public async Task<IActionResult> Bayar(
            string mahasiswaId,
            [FromBody] PembayaranDto dto)
        {
            var mahasiswa = await _context.Mahasiswas
                .FirstOrDefaultAsync(m => m.Id.ToString() == mahasiswaId);

            if (mahasiswa == null)
                return NotFound("Mahasiswa tidak ditemukan");

            var data = await _context.Keuangans
                .FirstOrDefaultAsync(x => x.MahasiswaId == mahasiswaId);

            if (data == null)
                return NotFound("Data keuangan tidak ditemukan");

            data.TotalBayar += dto.JumlahBayar;

            data.RiwayatPembayaran +=
                $"Pembayaran {dto.JumlahBayar} - {dto.Keterangan}; ";

            if (data.TotalBayar >= data.NilaiUkt)
            {
                data.StatusTagihan = "Lunas";
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Pembayaran berhasil",
                namaMahasiswa = mahasiswa.Nama,
                totalBayar = data.TotalBayar,
                statusTagihan = data.StatusTagihan
            });
        }

        [HttpGet("riwayat")]
        public async Task<IActionResult> GetRiwayat()
        {
            var data = await _context.Keuangans
                .Select(k => new
                {
                    k.MahasiswaId,
                    NamaMahasiswa = _context.Mahasiswas
                        .Where(m => m.Id.ToString() == k.MahasiswaId)
                        .Select(m => m.Nama)
                        .FirstOrDefault(),
                    k.RiwayatPembayaran
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("riwayat/{mahasiswaId}")]
        public async Task<IActionResult> GetRiwayatById(string mahasiswaId)
        {
            var data = await _context.Keuangans
                .Where(k => k.MahasiswaId == mahasiswaId)
                .Select(k => new
                {
                    k.MahasiswaId,
                    NamaMahasiswa = _context.Mahasiswas
                        .Where(m => m.Id.ToString() == k.MahasiswaId)
                        .Select(m => m.Nama)
                        .FirstOrDefault(),
                    k.RiwayatPembayaran
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound("Data tidak ditemukan");

            return Ok(data);
        }
    }
}