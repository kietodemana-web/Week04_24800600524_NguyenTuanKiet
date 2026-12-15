using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace Week04_24800600524_NguyenTuanKiet
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Thay đổi Server=... cho khớp với tên SQL Server trên máy của bạn (ví dụ: .\SQLEXPRESS hoặc (localdb)\MSSQLLocalDB)
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=QuanLySinhVienDB;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
