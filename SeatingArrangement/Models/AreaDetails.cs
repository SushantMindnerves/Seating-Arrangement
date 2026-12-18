using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class AreaDetails
    {
        public int Id { get; set; }      
        public string Building { get; set; }
        public string Floor { get; set; }
        public string Wing { get; set; }
        public string Carpet { get; set; }
        public string Saleable { get; set; }
     
    }
}