using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Communication.interfaces
{
    public interface ISensorClient
    {
        void Connect(string portName, int baudrate);
        void Disconnect();
        Task<(double temperature, double humidity)> ReadAsync();
        bool IsConnected { get; }
    }
}
