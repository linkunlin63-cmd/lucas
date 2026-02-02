using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw.SQL
{
    class SqlNow
    {

        public String QueryATTachResult(AttachmentModel aoiVo)//上一站是否
        {
            AttachmentModel aoiVoResult = null;
            String sql = "select Top 1 Result,JobNo, WorkOrder from BSFC_TESTDETAIL_ATTACHMENT where JobNo ='{0}' AND ItemNo = 3 order BY CreateDate DESC";

            sql = string.Format(sql, aoiVo.JobNo);
            try
            {


                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    aoiVoResult = new AttachmentModel
                    {
                        Result = reader.GetString(0),
                        JobNo = reader.GetString(1),

                        WorkOrder = reader.GetString(2)
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (aoiVoResult != null && aoiVoResult.Result.Equals("PASS"))
            {
                return aoiVoResult.WorkOrder;
            }
            else
            {
                return "ng";
            }

        }

        public String QueryRMGResultM4(Actuator_Model rivet)
        {
            Actuator_Model OstestResult = null;
            String sql = "select Top 1 Result,JobNo,ItemNo from BSFC_TESTDETAIL_ACTUATOR where JobNo ='{0}'AND ItemNo= '5' order by CreateDate desc";
          
            sql = string.Format(sql, rivet.JobNo);
        
            try
            {

                SqlDataReader reader = SqlServerHandler.QueryReader(sql);
                Console.WriteLine($"reader:{reader.HasRows}");
                if (reader.Read())
                {
                    OstestResult = new Actuator_Model
                    {
                        Result = reader.GetString(0),
                        JobNo = reader.GetString(1),
                        ItemNo = reader.GetInt32(2).ToString(),
                    };

                }

            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }

            if (OstestResult == null)
            {
                return "ok";
            }
            else if (OstestResult.Result.Equals("FAIL"))
            {
                return rivet.JobNo + " 在本站已锁定";
            }
            else
            {
                return rivet.JobNo + " 在本站已通过";
            }

        }

        public int AddTestright(Actuator_Model model)
        {
            string sql = "INSERT INTO BSFC_TESTDETAIL_ACTUATOR(WorkOrder,JobNo,ItemNo,TorqueValue,Result_TorqueValue,AngleValue,Result_AngleValue, "
                + "MachineNO,Line,WorkShift,CreateDate,CreateUser,Result,KeyValue,SampleFlag)VALUES "
                + "('{0}', '{1}', 4, '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', getdate(), '{9}', '{10}', '{11}', '{12}'), "
                + "('{0}', '{1}', 5, '{13}', '{3}', '{14}', '{5}', '{6}', '{7}', '{8}', getdate(), '{9}', '{10}', '{11}', '{12}') ";
              

            sql = string.Format(sql,
                model.WorkOrder,
                model.JobNo, // 你遗漏了这个 JobNo
                model.TorqueValue4,
                model.Result_TorqueValue,
                model.AngleValue4,
                model.Result_AngleValue,
                model.MachineNO,
                model.Line,
                model.WorkShift,
                model.CreateUser,
                model.Result,
                model.KeyValue,
                model.SampleFlag,
                model.TorqueValue5,
                model.AngleValue5
              
              );

            try
            {
                return SqlServerHandler.Update(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据库时发生异常！" + ex.Message);
            }
        }

        public async Task<(int totalCountRight, int failCountRight)> QueryYieldRIGHTAsync(string dateStart, string dateEnd)
        {
            int totalCountRight = 0;
            int failCountRight = 0;

            String sql = "SELECT " +
            "  COUNT (DISTINCT JobNo) AS Total_Count, " +
            "  COUNT (DISTINCT CASE WHEN Result = 'FAIL' THEN JobNo ELSE NULL END) AS Fail_Count " +
            "FROM BSFC_TESTDETAIL_ACTUATOR " +
            "WHERE  SampleFlag ='N' AND CreateDate BETWEEN '{0}' AND '{1}'";

            sql = string.Format(sql, dateStart, dateEnd);
            //var str = DateTime.Now.ToString() + "QueryYieldRIGHTAsync" + "--->" + sql+"\n";
            //File.AppendAllText(@"./main.txt", str);
            try
            {

                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    totalCountRight = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    failCountRight = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }
            return (totalCountRight, failCountRight);
        }
    }
}
