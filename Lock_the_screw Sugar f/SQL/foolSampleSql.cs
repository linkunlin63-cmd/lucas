using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw
{
    class foolSampleSql
    {
        public class SampleQueryResult
        {
            public string Status { get; set; }
            public string MaintenanceResult { get; set; }
        }
        public SampleQueryResult QuerySampleResult(SampleModel sample)
        {
            SampleModel FoolproofResult = null;
            String sql = "select Top 1 JobNo , MaintenanceResult from BSFC_POKA_YOKESAMPLE where JobNo ='{0}' ";

            sql = string.Format(sql,sample.JobNo);
            try
            {



                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    FoolproofResult = new SampleModel
                    {

                        JobNo = reader.GetString(0),
                        MaintenanceResult=reader.GetString(1)

                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (FoolproofResult == null)
            {
                return new SampleQueryResult { Status = "NG", MaintenanceResult = null }; // 卡站
            }
            else
            {
                return new SampleQueryResult { Status = "OK", MaintenanceResult = FoolproofResult.MaintenanceResult };//直接做不卡站

            }

        }

        public int CheackM3sampleName(string proNo)
        {
            string sql = "select count(*) from BSFC_POKA_YOKESAMPLE where JobNo='{0}' AND OperationName='FGOP08'";
            sql = string.Format(sql, proNo);
            try
            {
                //return Convert.ToInt32(SQLiteHelper.GetSingleResult(sql).ToString());
                return Convert.ToInt32(SqlServerHandler.ExecuteNonQuery(sql).ToString());
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public int CheackM4rightsampleName(string proNo)
        {
            string sql = "select count(*) from BSFC_POKA_YOKESAMPLE where JobNo='{0}' AND OperationName='FGOP23'";
            sql = string.Format(sql, proNo);
            try
            {
                //return Convert.ToInt32(SQLiteHelper.GetSingleResult(sql).ToString());
                return Convert.ToInt32(SqlServerHandler.ExecuteNonQuery(sql).ToString());
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
