namespace MachineManagementAPI.Models
{
    public class CustomerMaster
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<ComponentMaster> Components { get; set; } = new List<ComponentMaster>();
    }
}
