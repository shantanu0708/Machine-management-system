namespace MachineManagementAPI.Models
{
    public class LocationMaster
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Latitude { get; set; }   
        public decimal Longitude { get; set; } 

        // Navigation
        public ICollection<MachineMaster> Machines { get; set; } = new List<MachineMaster>();
    }
}
