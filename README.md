# BatteryMonitor - 电池监控上位机系统

基于 C# WinForm 开发的电池数据采集与监控系统，通过 Modbus RTU 协议读取 BMS 数据，实现实时监控、曲线显示、报警记录和历史查询。

## 技术栈
- **语言**：C# (.NET Framework 4.7.2)
- **通信协议**：Modbus RTU (NModbus4)
- **数据库**：SQLite
- **图表控件**：ScottPlot
- **开发工具**：Visual Studio 2022

## 核心功能
- Modbus RTU 数据采集（电压、电流、温度）
- 实时数据显示与曲线绘制
- 超压/超温报警（界面提示 + 数据库记录）
- 历史数据按时间范围查询
- 串口参数运行时配置
- 通信异常自动恢复

## 运行环境
- Windows 7/10/11
- Visual Studio 2022 或更高版本
- .NET Framework 4.7.2

## 操作步骤
1. 安装 Modbus Slave 模拟器，配置 COM 口和寄存器值
2. 打开项目，在配置区填写串口号、波特率和报警阈值
3. 点击"应用配置"，数据开始自动采集
4. 可通过"加载历史数据"查看数据库记录
5. 报警信息同时显示在界面和数据库中

## 项目结构
BatteryMonitor/
├── Form1.cs          // 主界面逻辑
├── DatabaseHelper.cs // 数据库操作
├── BatteryMonitor.sln // 解决方案文件
└── README.md

## 作者
lyq
