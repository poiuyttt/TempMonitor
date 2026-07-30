# TempMonitor - 温湿度监控系统

基于 .NET 8 的现代化 Windows Forms 工业桌面应用，通过 Modbus RTU 协议实时采集温湿度数据，支持数据存储、智能报警、历史查询与 Excel 导出。

## 技术栈

| 组件 | 库/框架 | 版本 | 用途 |
| --- | --- | --- | --- |
| 运行时 | .NET | 8.0 (LTS) | 基础运行环境 |
| UI 框架 | Windows Forms | 内置 | 桌面应用界面 |
| 图表 | WinForms.DataVisualization | 1.9 | 温湿度曲线图 |
| DI 容器 | Microsoft.Extensions.DependencyInjection | 8.x | 依赖注入 |
| 通用主机 | Microsoft.Extensions.Hosting | 8.x | 应用生命周期管理 |
| 配置 | Microsoft.Extensions.Configuration.Json | 8.x | appsettings.json 加载 |
| 数据库驱动 | Microsoft.Data.Sqlite | 8.x | SQLite 原生访问 |
| ORM | Dapper | 2.x | 轻量对象映射 |
| Modbus 通信 | NModbus + NModbus.Serial | 3.0 | Modbus RTU 协议 |
| Excel 导出 | NPOI | 2.8 | .xlsx 导出 |
| 日志 | NLog | 5.x | 分级日志与文件轮转 |
| 测试 | xUnit + Moq | 2.x / 4.x | 单元测试 |

## 项目结构

```
TempMonitor/
├── TempMonitor/                        # 主项目 (.NET 8 WinForms)
│   ├── Configuration/
│   │   └── AppConfig.cs                # 应用配置 POCO，绑定 appsettings.json
│   ├── Models/
│   │   ├── SensorData.cs               # 温湿度记录
│   │   ├── AlarmRecord.cs              # 报警记录
│   │   ├── UserInfo.cs                 # 用户信息（PBKDF2 哈希存储）
│   │   └── OperationLog.cs             # 操作日志
│   ├── Data/
│   │   ├── SqliteConnectionFactory.cs   # 连接工厂（WAL + TypeHandler + 写锁）
│   │   ├── SqliteDateTimeTypeHandler.cs # Dapper DateTime <-> TEXT 映射
│   │   ├── DatabaseInitializer.cs       # 首次建库 + 建表 + admin 账号
│   │   └── Repositories/
│   │       ├── Interfaces/              # 仓储接口（依赖倒置）
│   │       └── *.cs                     # Dapper 实现
│   ├── Communication/
│   │   ├── Interfaces/ISensorClient.cs  # 传感器抽象接口
│   │   └── ModbusRtuClient.cs           # NModbus 3.x 封装
│   ├── Services/
│   │   ├── Interfaces/                  # 服务接口
│   │   ├── ModbusService.cs             # 生产者-消费者采集引擎 + 看门狗
│   │   ├── AlarmService.cs              # 阈值判定 + 防抖 + 分级
│   │   ├── UserService.cs               # 登录验证 + 会话维护
│   │   ├── ExportService.cs             # NPOI Excel 导出
│   │   └── OperationLogService.cs       # 操作日志
│   ├── Presentation/
│   │   ├── LoginForm.cs                 # 登录窗体
│   │   ├── MainForm.cs                  # 主窗体（Chart + 实时数据）
│   │   ├── HistoryForm.cs               # 历史查询
│   │   └── SettingsForm.cs              # 配置管理
│   ├── Program.cs                       # 入口 + DI Host + 初始化
│   ├── appsettings.json                 # 运行时配置
│   ├── nlog.config                      # NLog 配置
│   └── TempMonitor.csproj
├── TempMonitor.Tests/                   # 测试项目 (xUnit + Moq)
│   ├── Data/SensorDataRepositoryTests.cs
│   ├── Services/AlarmServiceTests.cs
│   ├── Services/UserServiceTests.cs
│   └── Communication/ModbusRtuClientTests.cs
└── TempMonitor.slnx                     # 解决方案
```

### 架构设计

项目采用**分层 + 依赖倒置**架构，自上而下：

1. **Presentation** — WinForms 窗体，只依赖 Service 接口和事件
2. **Services** — 业务编排层，组合 Communication + Data 层接口
3. **Communication** — Modbus 协议封装，不依赖其他层
4. **Data** — Dapper + SQLite 数据访问，只依赖 Models
5. **Models** — 纯 POCO，零依赖

所有依赖通过 `Microsoft.Extensions.DependencyInjection` 注入，接口与实现分离，每层可独立测试。

## 功能特性

### 核心功能

- **实时采集** — Modbus RTU 协议（Slave=1, Register=0x0300），温湿度原始值 /10 精度转换
- **生产者-消费者模式** — `ConcurrentQueue<SensorData>` 解耦采集与处理，`System.Windows.Forms.Timer` 500ms 循环消费防积压
- **可视化图表** — 双 Y 轴（温度 / 湿度 %），X 轴为真实时间戳，>120 点自动滚动
- **看门狗自恢复** — 采集失败自动重连，10s 限频，连续 N 次失败触发"断连"告警
- **智能报警** — 4 维度阈值（温度上下限 + 湿度上下限），30s 同类型防抖，`(High-Low) * 0.2` 区间比例分级（Warning / Critical）

### 数据管理

- **SQLite 持久化** — WAL 模式 + `Mode=ReadWriteCreate`，Dapper 参数化 SQL，DateTime 自动映射
- **历史查询** — 按时间范围查询，时间边界修正 `Date.AddDays(1).AddSeconds(-1)`
- **Excel 导出** — NPOI `.xlsx`，三列（时间/温度/湿度）
- **自动清理** — 根据 `DataRetentionDays` 定期清除过期数据

### 系统管理

- **安全认证** — PBKDF2 加盐哈希（SHA-256、10000 迭代、16B salt、32B hash），`FixedTimeEquals` 防时序攻击
- **首次启动自动建库** — 自动创建 admin 用户并输出随机 16 位密码到 NLog 日志
- **角色权限** — Admin / User 双角色，非 Admin 隐藏用户管理和配置保存按钮
- **操作审计** — 登录、登出、配置修改等关键操作记录到数据库
- **结构化日志** — NLog 控制台 + 文件轮转，全中文输出

## 配置说明

配置文件 `appsettings.json`：

```json
{
  "AppConfig": {
    "SerialPort": { "PortName": "COM7", "BaudRate": 9600, "ReadTimeout": 2000, "WriteTimeout": 2000 },
    "Interval": 1000,
    "Alarm": { "TempHigh": 30, "TempLow": 5, "HumidityHigh": 90, "HumidityLow": 20 },
    "DataRetentionDays": 90
  }
}
```

| 配置项 | 类型 | 默认值 | 说明 |
| --- | --- | --- | --- |
| `SerialPort.PortName` | string | `COM7` | 串口号 |
| `SerialPort.BaudRate` | int | `9600` | 波特率 |
| `SerialPort.ReadTimeout` | int | `2000` | 读取超时 (ms) |
| `SerialPort.WriteTimeout` | int | `2000` | 写入超时 (ms) |
| `Interval` | int | `1000` | 采集间隔 (ms) |
| `Alarm.TempHigh` | double | `30` | 温度上限 (°C) |
| `Alarm.TempLow` | double | `5` | 温度下限 (°C) |
| `Alarm.HumidityHigh` | double | `90` | 湿度上限 (%) |
| `Alarm.HumidityLow` | double | `20` | 湿度下限 (%) |
| `DataRetentionDays` | int | `90` | 数据保留天数 |

## 数据库说明

系统使用 SQLite，数据库文件 `TempMonitor.db`。首次启动自动创建并开启 WAL 模式。

### 数据表

**SensorData** — 传感器数据

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| Id | INTEGER | 主键自增 |
| Temperature | REAL | 温度 (°C) |
| Humidity | REAL | 湿度 (%) |
| RecordTime | TEXT | 记录时间 (ISO 8601) |

**AlarmRecord** — 报警记录

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| Id | INTEGER | 主键自增 |
| AlarmType | TEXT | 类型 (TempHigh/TempLow/HumidHigh/HumidLow) |
| AlarmValue | REAL | 报警值 |
| Level | TEXT | 级别 (Warning/Critical) |
| RecordTime | TEXT | 记录时间 |
| Confirmed | INTEGER | 是否已确认 |

**UserInfo** — 用户信息

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| Id | INTEGER | 主键自增 |
| Username | TEXT | 用户名 (UNIQUE) |
| PasswordHash | BLOB | PBKDF2 哈希值 |
| Salt | BLOB | 随机盐值 (16B) |
| Role | TEXT | 角色 (Admin/User) |

**OperationLog** — 操作日志

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| Id | INTEGER | 主键自增 |
| Username | TEXT | 操作用户 |
| Action | TEXT | 操作内容 |
| RecordTime | TEXT | 记录时间 |

## 快速开始

### 环境要求

- Windows 10+ / Windows Server 2019+
- .NET 8.0 Desktop Runtime
- RS485 串口 + Modbus RTU 温湿度传感器
- 开发：Visual Studio 2026

### 运行

```bash
cd TempMonitor
dotnet run
# 或
dotnet publish -c Release -o ./publish
```

### 测试

```bash
dotnet test
# 输出：通过: 21，失败: 0，总计: 21
```

### 首次登录

首次启动时系统自动创建管理员账号，密码**写入日志文件** `logs/app-YYYY-MM-DD.log`：

```
2026-07-30 19:21:01.5307|INFO|TempMonitor.Data.DatabaseInitializer|Initial admin user created. Username: admin, Password: 9E3BD2DF76BAB1E9
```

> 用户名：`admin`，密码：日志中 16 位十六进制随机字符串。

## 使用说明

1. **启动** -> 登录窗输入 admin 凭据
2. **设置**（可选）-> 调整串口、阈值、采集间隔，点"保存"
3. **开始采集** -> 点击主界面「开始采集」，曲线和数值实时更新
4. **历史查询** -> 「历史数据」-> 选时间范围 ->「查询」
5. **导出** -> 历史界面点击「导出」-> 选择保存路径
6. **停止/退出** -> 点击「停止采集」或关闭窗口（自动释放 COM 口，防止锁死串口）

## 与旧版的主要改进

| 维度 | 旧版 (.NET Framework 4.8) | 新版 (.NET 8) |
| --- | --- | --- |
| 运行时 | .NET Framework 4.8 | .NET 8.0 LTS |
| 依赖注入 | 无 | `Microsoft.Extensions.Hosting` 全 DI |
| 数据库访问 | ADO.NET 手写 SQL | Dapper + 仓储模式 + 接口倒置 |
| Modbus | NModbus4 + 手动 CRC 组帧 | NModbus 3.x 全自动 |
| 密码存储 | **明文** | PBKDF2 加盐哈希 + `FixedTimeEquals` |
| 日志 | 中英混杂 | 全中文输出 |
| 测试 | 无 | 21 条 xUnit + Moq 全绿 |
| 架构 | 半分层 | 严格分层 + 依赖倒置 |
| 线程安全 | 手动 `lock` | `ConcurrentQueue` + `Timer` 生产者-消费者 |
| 看门狗 | 无 | 自动重连 + 10s 限频 |
| 报警分级 | 固定值 | 区间比例自适应 `(High-Low) * 0.2` |
