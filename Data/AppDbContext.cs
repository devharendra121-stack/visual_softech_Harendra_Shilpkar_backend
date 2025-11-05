using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using VisualAPPAPI.DTOs;
using VisualAPPAPI.Model;

namespace VisualAPPAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StudentMaster> student_master { get; set; }
        public DbSet<StudentDetail> student_detail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Define Primary Key for normal entities
            modelBuilder.Entity<StudentMaster>()
                .HasKey(s => s.StuId);

            modelBuilder.Entity<StudentDetail>()
                .HasKey(s => s.Id);

            // ✅ Define relationship between StudentMaster and StudentDetail
            modelBuilder.Entity<StudentDetail>()
                .HasOne(d => d.StudentMaster)
                .WithMany(m => m.Subjects)
                .HasForeignKey(d => d.StuId);

            // ✅ Mark the DTO as Keyless so EF doesn't expect a PK
            modelBuilder.Entity<StudentListDto>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}
