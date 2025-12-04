using Microsoft.EntityFrameworkCore;
using MachineManagementAPI.Models;

namespace MachineManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MachineManufacturer> MachineManufacturers { get; set; } = null!;
        public DbSet<LocationMaster> LocationMasters { get; set; } = null!;
        public DbSet<MachineMaster> MachineMasters { get; set; } = null!;
        public DbSet<CustomerMaster> CustomerMasters { get; set; } = null!;
        public DbSet<ComponentMaster> ComponentMasters { get; set; } = null!;
        public DbSet<ComponentOperationMaster> ComponentOperationMasters { get; set; } = null!;
    }
}
