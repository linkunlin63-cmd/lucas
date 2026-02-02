using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw
{
    class PLCArea
    {
        public static string Communication_PLC_IO = ConfigurationManager.AppSettings["Communication_PLC_IO"].ToString();
        public static string Allow_To_PLCRun = ConfigurationManager.AppSettings["Allow_To_PLCRun"].ToString();
        public static string Notification_scan_code_Left = ConfigurationManager.AppSettings["Notification_scan_code_Left"].ToString();
        public static string Angle1 = ConfigurationManager.AppSettings["Angle1"].ToString();
        public static string Angle2 = ConfigurationManager.AppSettings["Angle2"].ToString();
        public static string Angle3 = ConfigurationManager.AppSettings["Angle3"].ToString();
        public static string Torque1 = ConfigurationManager.AppSettings["Torque1"].ToString();
        public static string Torque2 = ConfigurationManager.AppSettings["Torque2"].ToString();
        public static string Torque3 = ConfigurationManager.AppSettings["Torque3"].ToString();
        public static string Left_Result = ConfigurationManager.AppSettings["Left_Result"].ToString();
        public static string Notify_the_host_to_read_data_Left = ConfigurationManager.AppSettings["Notify_the_host_to_read_data_Left"].ToString();
        public static string Left_Reset = ConfigurationManager.AppSettings["Left_Reset"].ToString();
        public static string Read_OK_Left = ConfigurationManager.AppSettings["Read_OK_Left"].ToString();
        public static string QCode_LeftState = ConfigurationManager.AppSettings["QCode_LeftState"].ToString();
        public static string Notification_scan_code_Right = ConfigurationManager.AppSettings["Notification_scan_code_Right"].ToString();

        public static string Angle4 = ConfigurationManager.AppSettings["Angle4"].ToString();
        public static string Angle5 = ConfigurationManager.AppSettings["Angle5"].ToString();
        public static string Torque4 = ConfigurationManager.AppSettings["Torque4"].ToString();
        public static string Torque5 = ConfigurationManager.AppSettings["Torque5"].ToString();
        public static string Right_Result = ConfigurationManager.AppSettings["Right_Result"].ToString();
        public static string Notify_the_host_to_read_data_right = ConfigurationManager.AppSettings["Notify_the_host_to_read_data_right"].ToString();
        public static string right_Reset = ConfigurationManager.AppSettings["right_Reset"].ToString();
        public static string Read_OK_Right = ConfigurationManager.AppSettings["Read_OK_Right"].ToString();
        public static string QCode_RightState = ConfigurationManager.AppSettings["QCode_RightState"].ToString();
    }
}
