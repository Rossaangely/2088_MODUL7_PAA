using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Models;
using System.Collections.Generic;

namespace SiakadKeuanganApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Mahasiswa> Mahasiswas { get; set; }
        public DbSet<Keuangan> Keuangans { get; set; }
    }
}