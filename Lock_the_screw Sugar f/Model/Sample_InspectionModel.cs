using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw.Model
{
    class Sample_InspectionModel
    {
        public int ID { get; set; }
        public string JobNo { get; set; }
        public string OperationName { get; set; }
        public string MaintenanceResult { get; set; }
        public string ActualResult { get; set; }
        public int NumberofSamples { get; set; }
        public string Signatory { get; set; }
        public DateTime CreateDate { get; set; }

        public string DelFlag { get; set; }


    }
}
