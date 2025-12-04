namespace MachineManagementAPI.Models
{
    public class MachineManufacturer
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<MachineMaster> Machines { get; set; } = new List<MachineMaster>();
    }
}
