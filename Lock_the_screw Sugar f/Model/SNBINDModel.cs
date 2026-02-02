using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw.Model
{
    class SNBINDModel
    {
        public int JobID { get; set; }
        public string JobNo { get; set; }
        public string SCode { get; set; }
        public string ACode { get; set; }
        public string DCode { get; set; }
        public DateTime CreateDate { get; set; }
        public string DelFlag { get; set; }

        
    }
}
