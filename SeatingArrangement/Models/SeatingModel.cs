using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class SeatingModel
    {
        public int SeatNumber { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Type { get; set; }
        public bool IsOccupied { get; set; }
        public class SeatingPlanViewModel
        {
            public List<SeatingModel> LeftWingSeats { get; set; }
            public List<SeatingModel> RightWingSeats { get; set; }

            public SeatingPlanViewModel()
            {
                LeftWingSeats = new List<SeatingModel>();
                RightWingSeats = new List<SeatingModel>();
            }
        }


    }
}