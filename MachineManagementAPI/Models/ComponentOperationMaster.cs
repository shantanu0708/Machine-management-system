namespace MachineManagementAPI.Models
{
    public class ComponentOperationMaster
    {
        public long Id { get; set; }
        public long ComponentId { get; set; }
        public long MachineId { get; set; }
        public string OperationCode { get; set; } = string.Empty;
        public string OperationName { get; set; } = string.Empty;
        public string OperationDescription { get; set; } = string.Empty;
        public Operation_type OperationType { get; set; }

        // Navigation
        public ComponentMaster Component { get; set; } = null!;
        public MachineMaster Machine { get; set; } = null!;
    }
}
