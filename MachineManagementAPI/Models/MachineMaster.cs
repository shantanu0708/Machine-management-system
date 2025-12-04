namespace MachineManagementAPI.Models
{
    public class MachineMaster
    {
        public long Id { get; set; }
        public string MachineName { get; set; } = string.Empty;
        public string MachineSerialNumber { get; set; } = string.Empty;
        public long MachineManufacturerId { get; set; }
        public string MachineModel { get; set; } = string.Empty;
        public short YearOfManufacture { get; set; }
        public Typeof_Machine TypeOfMachine { get; set; }
        public long LocationId { get; set; }

        // Navigation properties
        public MachineManufacturer Manufacturer { get; set; } = null!;
        public LocationMaster Location { get; set; } = null!;
        public ICollection<ComponentOperationMaster> ComponentOperations { get; set; } = new List<ComponentOperationMaster>();
    }
}
