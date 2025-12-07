using System.ComponentModel.DataAnnotations.Schema;

namespace MachineManagementAPI.Models
{
    public class LocationMaster
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(8,6)")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal Longitude { get; set; }

        // Navigation
        public ICollection<MachineMaster>? Machines { get; set; }
    }
}
