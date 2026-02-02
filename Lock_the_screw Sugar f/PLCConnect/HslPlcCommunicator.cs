using HslCommunication;
using HslCommunication.Profinet.Omron;
using HslCommunication.Profinet.Omron.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Lock_the_screw
{
    public class HslPlcCommunicator : IPlcCommunicator
    {
        private OmronFinsUdp omronfinsudp;

        public HslPlcCommunicator(OmronFinsUdp client)
        {
            omronfinsudp = client;
        }

        public bool ReadBool(string address)
        {
            var result = omronfinsudp.ReadBool(address);
            if (result.IsSuccess)
            {
                return result.Content;
            }
            else
            {
                throw new Exception($"读取失败: {result.ErrorCode} - {result.Message}");
            }
        }

        public short ReadShort16(string address)
        {
            var result = omronfinsudp.ReadInt16(address);
            if (result.IsSuccess)
            {
                return result.Content;
            }
            else
            {
                throw new Exception($"读取失败: {result.ErrorCode} - {result.Message}");
            }
        }
        public float ReadFloat(string address)
        {
            var result = omronfinsudp.ReadFloat(address);
            if (result.IsSuccess)
            {
                return result.Content;
            }
            else
            {
                throw new Exception($"读取失败: {result.ErrorCode} - {result.Message}");
            }
        }
        public int ReadInt32(string address)
        {
            var result = omronfinsudp.ReadInt32(address);
            if (result.IsSuccess)
            {
                return result.Content;
            }
            else
            {
                throw new Exception($"读取失败: {result.ErrorCode} - {result.Message}");
            }
        }
        public bool TryReadBool(string address, out bool value)
        {
            var result = omronfinsudp.ReadBool(address);
            if (result.IsSuccess)
            {
                value = result.Content;
                return true; // 读取成功
            }
            else
            {
                value = false; // 失败时返回默认值
                return false; // 读取失败
            }
        }
        public bool Write(string address, object value)
        {
            OperateResult result;

            if (value is bool boolValue)
            {
                result = omronfinsudp.Write(address, boolValue);
            }
            else if (value is short shortValue)
            {
                result = omronfinsudp.Write(address, shortValue);
            }
            else if (value is int intValue)
            {
                result = omronfinsudp.Write(address, intValue);
            }
            else
            {
                throw new ArgumentException("不支持的数据类型");
            }

            if (result.IsSuccess)
            {
                return true;
            }
            else
            {
                throw new Exception($"写入失败: {result.ErrorCode} - {result.Message}");
            }
        }
    }
}




