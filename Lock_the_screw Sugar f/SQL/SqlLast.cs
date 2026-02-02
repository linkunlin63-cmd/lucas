using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lock_the_screw.Model;
namespace Lock_the_screw.SQL
{
    class SqlLast
    {
        /// <summary>
        /// 查询表中产品是否存在做
        /// </summary>
        /// <param name="proNo"></param>
        /// <returns></returns>

        public String QueryAoiResult(RivertModel aoiVo)//上一站是否
        {
            RivertModel aoiVoResult = null;
            String sql = "select Top 1 Result,JobNo, WorkOrder from BSFC_TESTDETAIL_RIVETINGDEPTH_AOI where JobNo ='{0}' order BY CreateDate DESC";

            sql = string.Format(sql, aoiVo.JobNo);
            try
            {


                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    aoiVoResult = new RivertModel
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
        /// <summary>
        /// 本站M3如何做过还是没做过等等
        /// </summary>
        /// <param name="rivet"></param>
        /// <returns></returns>
        public String QueryRMGResultM3(AttachmentModel rivet)
        {
            AttachmentModel OstestResult = null;
            String sql = "select Top 1 Result,JobNo,ItemNo from BSFC_TESTDETAIL_ATTACHMENT where JobNo ='{0}'AND ItemNo=3 order by CreateDate desc";

            sql = string.Format(sql, rivet.JobNo);
            try
            {

                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    OstestResult = new AttachmentModel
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
        //插入信息，更改信息，插入防呆，看看有没有插入上2
        /// <summary>
        /// 插入信息
        //public int AddTest1(AttachmentModel model)
        //{
        //    string sql = "insert into BSFC_SENSORCABLE_TESTDETAIL_TEPIN(WorkOrder,JobNo,ltemNo,TorqueValue,Result_TorqueValue,AngleValue,Result_AngleValue,"
        //        + "MachineNO,Line,WorkShift,CreateDate,CreateUser,Result,KeyValue,SampleFlag)Values" +
        //        "('{0}','{1}',1,'{2}','{3}','{4}','{5}','{6}','{7}','{8}',getdate(),'{9}','{10}','{11}','{12}')" +
        //        "('{0}','{1}',2,'{13}','{3}','{14}','{5}','{6}','{7}','{8}',getdate(),'{9}','{10}','{11}','{12}')" +
        //        "('{0}','{1}',3,'{15}','{3}','{16}','{5}','{6}','{7}','{8}',getdate(),'{9}','{10}','{11}','{12}')";


        //    sql = string.Format(sql,model.WorkOrder,model.TorqueValue1,model.Result_TorqueValue,model.AngleValue1,model.Result_AngleValue+
        //        model.MachineNO,model.Line,model.WorkShift,model.CreateUser,model.Result,model.KeyValue,model.SampleFlag+
        //        model.TorqueValue2,model.AngleValue2,model.TorqueValue3,model.AngleValue3);
        //    try
        //    {

        //        return SqlServerHandler.Update(sql);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw new Exception("插入数据库时访问数据库发生异常！" + ex.Message);
        //    }

        //}
        public int AddTest1(AttachmentModel model)
        {
            string sql = "INSERT INTO BSFC_TESTDETAIL_ATTACHMENT(WorkOrder,JobNo,ItemNo,TorqueValue,Result_TorqueValue,AngleValue,Result_AngleValue, "
                + "MachineNO,Line,WorkShift,CreateDate,CreateUser,Result,KeyValue,SampleFlag)VALUES "
                + "('{0}', '{1}', 1, '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', getdate(), '{9}', '{10}', '{11}', '{12}'), "
                + "('{0}', '{1}', 2, '{13}', '{3}', '{14}', '{5}', '{6}', '{7}', '{8}', getdate(), '{9}', '{10}', '{11}', '{12}'), "
                + "('{0}', '{1}', 3, '{15}', '{3}', '{16}', '{5}', '{6}', '{7}', '{8}', getdate(), '{9}', '{10}', '{11}', '{12}')";

            sql = string.Format(sql,
                model.WorkOrder,
                model.JobNo, // 你遗漏了这个 JobNo
                model.TorqueValue1,
                model.Result_TorqueValue,
                model.AngleValue1,
                model.Result_AngleValue,
                model.MachineNO,
                model.Line,
                model.WorkShift,
                model.CreateUser,
                model.Result,
                model.KeyValue,
                model.SampleFlag,
                model.TorqueValue2,
                model.AngleValue2,
                model.TorqueValue3,
                model.AngleValue3);

            try
            {
                return SqlServerHandler.Update(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据库时发生异常！" + ex.Message);
            }
        }
        public int AddTestSamplc(Sample_InspectionModel model)//插入防呆的数据表
        {
            string sql = "INSERT INTO BSFC_SAMPLE_INSPECTION(JobNo,OperationName,MaintenanceResult,ActualResult,CreateDate)VALUES"
                + "('{0}','{1}','{2}','{3}',getdate())";



            sql = string.Format(sql, model.JobNo,model.OperationName, model.MaintenanceResult, model.ActualResult);
                
    

            try
            {
                return SqlServerHandler.Update(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据库时发生异常！" + ex.Message);
            }
        }
        public int CheackM3XZQ(string proNo)
        {
            string sql = "select count(*) from BSFC_SNBIND_CPD where ACode='{0}' ";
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
        public int CheackM3XZQmainsn(string proNo)
        {
            string sql = "select count(*) from BSFC_SNBIND_CPD where JobNo='{0}' ";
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
        public int LockZXQ(SNBINDModel model)
        {
            string sql = "update  BSFC_SNBIND_CPD  set ACode='{0}',CreateDate=getdate() where JobNo='{1}'";
            sql = string.Format(sql, model.ACode,model.JobNo);
            try
            {
                //return SQLiteHelper.Update(sql);
                return SqlServerHandler.Update(sql);
            }
            catch (Exception ex)
            {

                throw new Exception("插入数据库时访问数据库发生异常！" + ex.Message);
            }
        }


        public async Task<(int totalCount, int failCount)> QueryYieldAsync(string dateStart, string dateEnd)
        {
            int totalCount = 0;
            int failCount = 0;
            
            String sql = "SELECT " +
            "  COUNT (DISTINCT JobNo) AS Total_Count, " +
            "  COUNT (DISTINCT CASE WHEN Result = 'FAIL' THEN JobNo ELSE NULL END) AS Fail_Count " +
            "FROM BSFC_TESTDETAIL_ATTACHMENT " +
            "WHERE  SampleFlag ='N' AND CreateDate BETWEEN '{0}' AND '{1}'";
            sql = string.Format(sql, dateStart, dateEnd);
            //var str=DateTime.Now.ToString()+ "QueryYieldAsync"+"--->"+sql+"\n";
            //File.AppendAllText(@"./main.txt", str);
            try
            {

                SqlDataReader reader = SqlServerHandler.QueryReader(sql);

                if (reader.Read())
                {
                    totalCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    failCount = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("插入数据时访问数据库发生异常！" + ex.Message);
            }
            return (totalCount, failCount);
        }
    }
}
