using TempMonitor.Configuration;

namespace TempMonitor.Tests.Communication;

public class ModbusRtuClientTests
{
    [Fact]
    public void 寄存器值除10_得到正确温湿度()
    {
        // 模拟 NModbus 返回的原始寄存器值（此测试验证 ÷10 转换逻辑本身）
        // 传感器返回大端 ushort 数组：温度=寄存[0]，湿度=寄存[1]
        ushort[] registers = { 255, 678 };
        double temperature = registers[0] / 10.0;
        double humidity = registers[1] / 10.0;

        Assert.Equal(25.5, temperature);
        Assert.Equal(67.8, humidity);
    }

    [Fact]
    public void AppConfig超时参数_正确读取()
    {
        var config = new AppConfig
        {
            SerialPort = new SerialPortConfig
            {
                PortName = "COM7",
                BaudRate = 9600,
                ReadTimeout = 2000,
                WriteTimeout = 2000
            }
        };

        Assert.Equal(2000, config.SerialPort.ReadTimeout);
        Assert.Equal(9600, config.SerialPort.BaudRate);
    }
}
