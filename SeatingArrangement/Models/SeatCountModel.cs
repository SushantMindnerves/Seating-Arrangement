using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class SeatCountModel
    {
            public string EmployeeName { get; set; }
            public string BuildingName { get; set; }
            public string FloorName { get; set; }
            public string Wing { get; set; }
            public string BU { get; set; }
            public string Vertical { get; set; }
            public string Department { get; set; }
            public string Department1 { get; set; }
            public string Department2 { get; set; }
            public string Department3 { get; set; }
            public string Department4 { get; set; }
            public string Department5 { get; set; }
            public int Cubical { get; set; }
            public int MC { get; set; }
            public int LC { get; set; }
            public int WS { get; set; }
            public int BR { get; set; }
            public int MR { get; set; }
            public int Communication_Room { get; set; }
            public int Room_visitor { get; set; }
            public int Utility { get; set; }
            public int CC_TV_Room { get; set; }
            public int Total { get; set; }       
            public int SFT { get; set; }
            public string Type { get; set; }
            public int TotalSeat { get; set; }       
            public long TotalAmount { get; set; }       
        
    }
}