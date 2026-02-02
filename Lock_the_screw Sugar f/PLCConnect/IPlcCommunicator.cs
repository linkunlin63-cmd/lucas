using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lock_the_screw
{
    public interface IPlcCommunicator
    {
        bool ReadBool(string address);
        short ReadShort16(string address);
        float ReadFloat(string address);
        int ReadInt32(string address);
        bool Write(string address, object value);
        bool TryReadBool(string address, out bool value);
    }
}
