namespace SeatingArrangement.Models
{
    public class UserInfo
    {
        public string userId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string EmailId { get; set; }
        public string Roles { get; set; }
        public string DomainID { get; set; }
        public string Designation { get; set; }
        public string Manager { get; set; }
        public string Mobile { get; set; }
        public string Department { get; set; }
        public string Grade { get; set; }
        public string EmpCode { get; set; }
        public string Telephone { get; set; }
        public string location { get; set; }
        public string Segment { get; set; }
        public string Company { get; set; }
        public string Title { get; set; }
        public string DeputyForDomainId { get; set; }
        public int ManagerCount { get; set; }
        public string Type { get; set; }
        public string RoleId { get; set; }
        public bool IsSPOC { get; set; }
        public bool IsTPM { get; set; }
        public bool IsTPM2 { get; set; }
        public bool IsTPMApproval { get; set; }
        public bool IsQPM { get; set; }
        public bool IsPM { get; set; }
        public bool IsRM { get; set; }
        public bool IsPL { get; set; }
        public bool IsFT { get; set; }
        public bool IsIOCodeAccess{ get; set; }
        public int IOCodeAccess{ get; set; }
        public bool IsAdmin { get; set; }
        public bool IsManHourRptAccess { get; set; }
        public int ManHourRptAccess { get; set; }
        public bool IsActive { get; set; }
    }
}