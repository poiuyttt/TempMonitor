using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Configuration
{
    public class AppConfig
    {
        public SerialPortConfig SerialPort { get; set; } = new();
        public int Interval { get; set; } = 1000;
        public AlarmConfig Alarm { get; set; } = new();
        public int DataRetentionDays { get; set; } = 90;
    }

    public class SerialPortConfig
    {
        public string PortName { get; set; } = "COM7";
        public int BaudRate { get; set; } = 9600;
        public int ReadTimeout { get; set; } = 2000;
        public int WriteTimeout { get; set; } = 2000;
    }

    public class AlarmConfig
    {
        public double TempHigh { get; set; } = 30;
        public double TempLow { get; set; } = 5;
        public double HumidityHigh { get; set; } = 90;
        public double HumidityLow { get; set; } = 20;
    }
}
