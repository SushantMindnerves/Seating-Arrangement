using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeatingArrangement.Models
{
    public class ClsResponse
    {
        public bool IsSuccess { get; set; }
        public long Id { get; set; }
        public string Msg { get; set; }
        public bool IsWarn { get; set; }
        public bool IsInfo { get; set; }
        public bool IsSessionExpire { get; set; }
        public dynamic sData { get; set; }
    }
}