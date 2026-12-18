using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class UserAttribute
    {
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string DomainId { get; set; }
        public string EmailId { get; set; }
        public string Designation { get; set; }
        public string CountryName { get; set; }
        public string DeptName { get; set; }
    }
}