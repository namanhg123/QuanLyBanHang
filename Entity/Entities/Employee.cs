namespace Entity.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
