using Microsoft.EntityFrameworkCore;
using System;

namespace RealTimeDashboard.Data
{
    public class DashboardDbContext : DbContext
    {
        public DashboardDbContext(DbContextOptions<DashboardDbContext> options)
            : base(options) { }

        public DbSet<ContData> tblContData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map tblContData to the "tblContData" table
            modelBuilder.Entity<ContData>().ToTable("tblContData");
            base.OnModelCreating(modelBuilder);
        }
    }

    public class ContData
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public int Value { get; set; }
    }
}
