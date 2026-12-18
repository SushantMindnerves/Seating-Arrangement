using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class CommonConstants
    {
        public static string
            SP_GetSeatCountByBU = "sp_GetSeatCountByBU",
            SP_GetSeatCountByRole = "sp_GetSeatCountByRole",
            SP_GetSeatCountByType = "sp_GetSeatCountByType",
            SP_GetSeatCountByTypeForTabel = "sp_GetSeatCountByTypeForTable",
            SP_GetSeatCountByBUForTabel = "sp_GetSeatCountByBUForTable",
            SP_GetConsolidatedSeatCountByType = "sp_GetConsolidatedSeatCountByType",
            SP_GetConsolidatedSeatCountByTypeVacant = "sp_GetConsolidatedSeatCountByTypeVacant",
            SP_GetConsolidatedSeatCountByTypeOcuupied = "sp_GetConsolidatedSeatCountByTypeOcuupied",
            SP_GetConsolidatedSeatCountByBU = "sp_GetConsolidatedSeatCountByBU",
            SP_GetConsolidatedSeatCountByBUNew = "sp_GetConsolidatedSeatCountByBUNew",
            SP_GetConsolidatedSeatCountByBUandDeptAmount = "sp_GetConsolidatedSeatCountByBUandDeptAmount",
            SP_GetConsolidatedSeatCountByBUandDept = "sp_GetConsolidatedSeatCountByBUandDept";

    }
}