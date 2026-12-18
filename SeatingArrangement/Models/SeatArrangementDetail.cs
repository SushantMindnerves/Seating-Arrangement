using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class SeatArrangementDetail
    {
        public long Id { get; set; }
        public string SearchEmp { get; set; }
        public string EmpDomailId { get; set; }
        public string EmployeeName { get; set; }
        public string BuildingName { get; set; }
        public string FloorName { get; set; }
        public string Wing { get; set; }

        public string WingName { get; set; }
        public string Type { get; set; }
        public string AllocatedNumberWS { get; set; }
        public string Vacant { get; set; }
        public string Location { get; set; }
        public string BusinessUnit { get; set; }
        public string Department1 { get; set; }
        public string Department2 { get; set; }
        public string Department { get; set; }
        public bool IsOccupied { get; set; }
        public DateTime CreatedOn { get; set; }
        public string SeatType { get; set; }
        public string EmpType {  get; set; }
        public string SeatCount { get; set; }
        public string Status { get; set; }
        public string TypeCode { get; set; }
        public string VerticalName { get; set; }
        public string SFT { get; set; }
        public string SFTWithCA { get; set; }
        public string SFTCostAllo { get; set; }
        public string Grade { get; set; }
        public string CostCenter { get; set; }
        public string EmpSubGrpText { get; set; }
        public string CCDescription { get; set; }
        public string CoreDepartment { get; set; }
        public string SubDepartment { get; set; }
    }
}