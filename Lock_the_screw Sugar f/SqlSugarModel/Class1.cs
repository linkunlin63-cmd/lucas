using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
namespace Lock_the_screw.SqlSugarModel
{
    [SugarTable("BSFC_SAMPLE_INSPECTION")]
    public class BSFC_SAMPLE_INSPECTION
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, IsNullable = false)]
        public int ID { get; set; }

        [SugarColumn(Length = 100, IsNullable = false)]
        public string JobNo { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string OperationName { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string MaintenanceResult { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string ActualResult { get; set; }

        [SugarColumn(IsNullable = true)]
        public int? NumberOfSamples { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string Signatory { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? CreateDate { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string Property01 { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string Property02 { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string Property03 { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string Property04 { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string Property05 { get; set; }

        [SugarColumn(Length = 20, IsNullable = false)]
        public string DelFlag { get; set; }
    }
}
