using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NModbus;
using NModbus.Interfaces;
using NModbus.Serial;
using TempMonitor.Communication.interfaces;
using TempMonitor.Configuration;

namespace TempMonitor.Communication
{
    public class ModbusRtuClient : ISensorClient, IDisposable
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly int _readTimeout;
        private readonly int _writeTimeout;

        private SerialPort? _serialPort;
        private IModbusMaster? _master;

        public ModbusRtuClient(AppConfig config)
        {
            _readTimeout = config.SerialPort.ReadTimeout;
            _writeTimeout = config.SerialPort.WriteTimeout;
        }

        public bool IsConnected => _serialPort?.IsOpen ?? false;

        public void Connect(string portName, int baudrate)
        {
            if (_serialPort != null)
                throw new InvalidOperationException("Already connected. Call Disconnect() first.");

            _serialPort = new SerialPort(portName, baudrate)
            {
                ReadTimeout = _readTimeout,
                WriteTimeout = _writeTimeout,
            };
            _serialPort.Open();

            var factory = new ModbusFactory();
            _master = factory.CreateRtuMaster(new SerialPortAdapter(_serialPort));

            Logger.Info($"Connected to sensor on {portName} @ {baudrate} baud.");
        }

        public async Task<(double temperature, double humidity)> ReadAsync()
        {
            if (_master == null)
                throw new InvalidOperationException("Not connected. Call Connect() first.");

            ushort[] registers = await _master.ReadHoldingRegistersAsync(
                slaveAddress: 1,
                startAddress: 0x0300,
                numberOfPoints: 2
            );

            double temperature = registers[0] / 10.0;
            double humidity = registers[1] / 10.0;

            return (temperature, humidity);
        }

        public void Disconnect()
        {
            if (_master != null)
            {
                _master.Dispose();
                _master = null;
            }

            if (_serialPort != null)
            {
                try
                {
                    _serialPort.Close();
                }
                catch
                { /* 忽略关闭时的异常 */
                }
                _serialPort.Dispose();
                _serialPort = null;
            }

            Logger.Info("Disconnected from sensor.");
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
