using KhoXayDung.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace KhoXayDung.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser> // Thay đổi ở đây
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DanhMucVatTu> DanhMucVatTus { get; set; }
        public DbSet<VatTu> VatTus { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietNhap> ChiTietNhaps { get; set; }
        public DbSet<PhieuXuat> PhieuXuats { get; set; }
        public DbSet<ChiTietXuat> ChiTietXuats { get; set; }

        // Có thể thêm cấu hình bổ sung nếu cần
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<PhieuNhap>()
                .HasOne(p => p.NguoiTao)
                .WithMany()
                .HasForeignKey(p => p.NguoiTaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuXuat>()
                .HasOne(p => p.NguoiTao)
                .WithMany()
                .HasForeignKey(p => p.NguoiTaoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}