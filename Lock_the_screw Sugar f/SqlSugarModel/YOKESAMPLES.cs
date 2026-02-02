using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw.SqlSugarModel
{
    [SugarTable("BSFC_POKA_YOKESAMPLE")] //当和数据库名称不一样可以设置表别名 指定表明
    public class BSFC_POKA_YOKESAMPLE
    {
        [SugarColumn(IsPrimaryKey = true, Length = 100)]
        public string JobNo { get; set; }

        [SugarColumn(IsNullable = false)]
        public int JobID { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string SCode { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string ACode { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string DCode { get; set; }

        [SugarColumn(Length = 100, IsNullable = true)]
        public string TypeCode { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string OperationName { get; set; }

        [SugarColumn(Length = 50, IsNullable = true)]
        public string MaintenanceResult { get; set; }

        [SugarColumn(IsNullable = true)]
        public DateTime? CreateDate { get; set; }

        [SugarColumn(Length = 20, IsNullable = true)]
        public string DelFlag { get; set; }
    }
}
