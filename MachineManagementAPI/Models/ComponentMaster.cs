namespace MachineManagementAPI.Models
{
    public class ComponentMaster
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public string ComponentName { get; set; } = string.Empty;
        public string PartNo { get; set; } = string.Empty;
        public string ECN { get; set; } = string.Empty;

        // Navigation 
        public CustomerMaster Customer { get; set; } = null!;
        public ICollection<ComponentOperationMaster> Operations { get; set; } = new List<ComponentOperationMaster>();
    }
}
