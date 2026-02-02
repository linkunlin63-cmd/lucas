using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;


namespace Lock_the_screw
{
    class SqlServerHandler
    {
        private static string connString = ConfigurationManager.ConnectionStrings["TSC-SFC"].ToString();
        /// <summary>
        /// 执行insert，update，delete等操作
        /// </summary>
        /// <param name="sql">普通的sql语句或存储过程</param>
        /// <param name="param">参数数组</param>
        /// <param name="isProcedure">是否是存储过程</param>
        /// <returns>返回受影响的行数</returns>
        public static int Update(string sql, SqlParameter[] param = null, bool isProcedure = false, bool db = true)
        {
            SqlConnection conn = new SqlConnection(connString);

            SqlCommand cmd = new SqlCommand(sql, conn);
            if (param != null)
                cmd.Parameters.AddRange(param);
            if (isProcedure)
                cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw new Exception("执行Update方法发生异常！" + ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        /// <summary>
        /// 查询结果集
        /// </summary>
        /// <param name="sql">普通的sql语句或存储过程</param>
        /// <param name="param">参数数组</param>
        /// <param name="isProcedure">是否是存储过程</param>
        /// <returns>返回查询结果集</returns>
        public static SqlDataReader QueryReader(string sql, SqlParameter[] param = null, bool isProcedure = false)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (param != null)
                cmd.Parameters.AddRange(param);
            if (isProcedure)
                cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {

                throw new Exception("执行QueryReader方法发生异常！" + ex.Message);
            }
        }

        /// <summary>
        /// 返回单一结果
        /// </summary>
        /// <param name="sql">sql语句或存储过程</param>
        /// <param name="param">参数数组</param>
        /// <param name="isProcedure">是否是存储过程</param>
        /// <returns></returns>
        public static object ExecuteNonQuery(string sql, SqlParameter[] param = null, bool isProcedure = false)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            if (param != null)
                cmd.Parameters.AddRange(param);
            if (isProcedure)
                cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {

                throw new Exception("执行QueryReader方法发生异常！" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// 返回数据集查询
        /// </summary>
        /// <param name="dicSql">表名称对应的sql语句</param>
        /// <returns></returns>
        public static DataSet GetDataSet(Dictionary<string, string> dicSql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                foreach (var key in dicSql.Values)
                {
                    cmd.CommandText = dicSql[key];
                    da.Fill(ds, key);
                }
                return ds;
            }
            catch (Exception ex)
            {

                throw new Exception("执行QueryReader方法发生异常！" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        /// <summary>
        /// 返回DataSet数据集查询
        /// </summary>
        /// <param name="sql">sql语句</param>
        /// <returns>返回结果集</returns>
        public static DataSet GetDataSet(string sql)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            try
            {
                conn.Open();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {

                throw new Exception("执行QueryReader方法发生异常！" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// 执行事务方法
        /// </summary>
        /// <param name="dicParam">sql语句和参数的字典</param>
        /// <returns></returns>
        public static bool UpdateByTran(Dictionary<string, SqlParameter[]> dicParam)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            try
            {
                conn.Open();
                cmd.Transaction = conn.BeginTransaction();//开启事务
                foreach (string sql in dicParam.Keys)
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(dicParam[sql]);
                    cmd.ExecuteNonQuery();
                }
                cmd.Transaction.Commit();//提交事务
                return true;
            }
            catch (Exception ex)
            {
                if (cmd.Transaction != null)
                {
                    cmd.Transaction.Rollback();//回滚事务
                }
                throw new Exception("执行Update方法发生异常！" + ex.Message);
            }
            finally
            {
                if (cmd.Transaction != null)
                {
                    cmd.Transaction = null;//清空事务
                }
                conn.Close();
            }

        }

        /// <summary>
        /// 启用事务执行多条SQL语句
        /// </summary>      
        /// <param name="sqlList">SQL语句列表</param>      
        /// <returns></returns>
        public static bool UpdateByTran(List<string> sqlList)
        {
            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            try
            {
                conn.Open();
                cmd.Transaction = conn.BeginTransaction();   //开启事务
                foreach (string itemSql in sqlList)//循环提交SQL语句
                {
                    cmd.CommandText = itemSql;
                    cmd.ExecuteNonQuery();
                }
                cmd.Transaction.Commit();  //提交事务(同时自动清除事务)
                return true;
            }
            catch (Exception ex)
            {
                if (cmd.Transaction != null)
                    cmd.Transaction.Rollback();//回滚事务(同时自动清除事务)
                throw new Exception("调用事务方法UpdateByTran(List<string> sqlList)时出现错误：" + ex.Message);
            }
            finally
            {
                if (cmd.Transaction != null)
                    cmd.Transaction = null;
                conn.Close();
            }
        }

        /// <summary>
        /// 获取服务器时间
        /// </summary>
        /// <returns></returns>
        public static DateTime GetDateTime()
        {
            return Convert.ToDateTime(ExecuteNonQuery("select getdate()"));
        }
    }

}
