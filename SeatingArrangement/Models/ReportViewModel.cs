using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class ReportViewModel
    {
        public DataTable SeatCounts { get; set; }
        public DataTable SeatCountsOccupied { get; set; }
        public DataTable SeatCountsVacant { get; set; }
        public string SeatCountsStr { get; set; }
        public string SeatCountsOccupiedStr { get; set; }
        public string SeatCountsVacantStr { get; set; }
    }
}