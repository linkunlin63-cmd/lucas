using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw
{
    class AttachmentModel
    {
        public int ID { get; set; }
        public string WorkOrder { get; set; }
        public string JobNo { get; set; }
        public string ItemNo { get; set; }
        public string TorqueValue1 { get; set; }
        public string Result_TorqueValue { get; set; }

        public string AngleValue1 { get; set; }
        public string Result_AngleValue { get; set; }
        public string TorqueValue2 { get; set; }
        //public string Result_TorqueValue2 { get; set; }

        public string AngleValue2 { get; set; }
        //public string Result_AngleValue2 { get; set; }
        public string TorqueValue3 { get; set; }
        //public string Result_TorqueValue3 { get; set; }

        public string AngleValue3 { get; set; }
        //public string Result_AngleValue3 { get; set; }
        public string MachineNO { get; set; }
        public string Line { get; set; }
        public string WorkShift { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string Result { get; set; }
        public string KeyValue { get; set; }
        public string SampleFlag { get; set; }
    }
}
