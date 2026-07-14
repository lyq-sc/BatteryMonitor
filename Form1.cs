using Modbus.Device;
using System;
using System.Collections.Generic;  
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using ScottPlot;
using System.Drawing.Text;
using System.Runtime.Remoting.Channels;
using System.Data.Common;
namespace BatteryMonitor
{
    public partial class Form1 : Form
    {
        SerialPort port;
        IModbusMaster master;
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private List<double> lblVoltageHistory = new List<double>();
        private string configPort = "COM2";
        private int configBuadRate = 9600;
        private double configVoltageThreshold = 4.2;
        private double configTemperatureThreshold = 60;
         


        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)//初始化串口，创建Modbus主站，打开串口，初始化数据库
        {
            //port 插在电脑上的数据线
            port = new SerialPort("COM2", 9600, Parity.None, 8, StopBits.One);
            master = ModbusSerialMaster.CreateRtu(port);//ModbusSerialMaster.CreateRtu(port)给数据线装上翻译器，命名为master
            port.ReadTimeout = 1000; 
            port.WriteTimeout = 1000;
            port.Open();
            dbHelper.InitializeDatabase();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true; 
            timer1.Start();
            txtPort.Text = configPort;  
            txtxBaudRate.Text = configBuadRate.ToString();
            txtVoltageThreshold.Text = configVoltageThreshold.ToString();
            txtxTemperatureThreshold.Text = configTemperatureThreshold.ToString();
            dtpEnd.Value = DateTime.Now;
            dtpStart.Value = DateTime.Now.AddDays(-7);
                    
        }

        private void timer1_Tick(object sender, EventArgs e)//读取Modbus数据，更新UI,更新曲线，异常报警判断，存入数据库
            //先在主线程关闭定时器，开通子线程，完成一次工作，额案后再打开定时器，重复上述工作;并非之前理解的，在子线程打开定时器 
        {
            timer1.Enabled = false;//窗体上看得见，Invoke交给主线程改，只存在在代码里，窗体上看不见，子线程随便改
            Task.Run(() =>//主线程同一时间只能干一件事,Task.Run开辟子线程Task.Run(()=>
            {
                try
                {
                    ushort[] result = master.ReadHoldingRegisters(1, 0, 3);
                    this.Invoke((Action)(() =>//this,Invoke((Action)(()=>
                    {
                        listBox1.Items.Add($"Timer1触发-{DateTime.Now}");
                        lblVoltage.Text = result[0].ToString();
                        lblCurrent.Text = result[1].ToString();
                        lblTemperature.Text = result[2].ToString();
                        lblVoltageHistory.Add(result[0] / 10.0);
                        if (lblVoltageHistory.Count > 100)
                        {
                            lblVoltageHistory.RemoveAt(0);
                            formsPlot1.Plot.Clear();
                        } 
                        formsPlot1.Plot.Add.Scatter(Enumerable.Range(0, lblVoltageHistory.Count).Select(i => (double)i).ToArray(), lblVoltageHistory.ToArray());
                        formsPlot1.Refresh();
                        if (result[0] > configVoltageThreshold * 10) 
                        {
                            string msg = $"电压过高:{result[0]}V";
                             listBox1.Items.Add($"警报:电压过高:{msg } -{DateTime.Now}");
                            listBox1.ForeColor = System.Drawing.Color.Red;
                            dbHelper.InsertAlarmLog("电压", result[0], msg);
                        }
                        else
                        {
                            listBox1.ForeColor = System.Drawing.Color.Black;
                        }
                        if (result[2] >configTemperatureThreshold*10)
                        {
                            string msg = $"温度过高:{result[2]}℃";
                            listBox1.Items.Add($"警报:温度过高{msg} -{DateTime.Now}");
                            dbHelper.InsertAlarmLog("温度", result[2], msg);
                        }
                    }));
                    dbHelper.InsertData(result[0] / 10.0, result[1] / 10.0, result[2] / 10.0);
                }
                catch (Exception ex)
                {
                    this.Invoke((Action)(() =>
                    {
                        listBox1.Items.Add($"错误 {ex.Message}-{DateTime.Now}");

                        // 尝试重新连接
                        try
                        {
                            if (port.IsOpen) port.Close();
                            port.Open();
                            master = ModbusSerialMaster.CreateRtu(port);
                            listBox1.Items.Add($"串口已重新打开 - {DateTime.Now}");
                        }
                        catch (Exception reopenEx)
                        {
                            listBox1.Items.Add($"重新打开失败: {reopenEx.Message}");
                        }

                        timer1.Enabled = true;
                    }));
                }
                finally
                {
                    this.Invoke((Action)(() =>
                    {
                        timer1.Enabled = true;
                        listBox1.Items.Add($"重新启用 -{DateTime.Now}");
                    }));
                }
            });
        }
        
        private void formsPlot1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)//历史数据查询，并根据选定时间查询数据库并在表格中显示
        {
            var data = dbHelper.GetDataByTimeRange(dtpStart.Value,dtpEnd.Value);//data的内容为result
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = data.Select(d => new
            {
                时间 = d.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                电压 = d.voltage.ToString("0.00"),
                电流 = d.current.ToString("0.00"),
                温度 = d.temperature.ToString("0.00")
            }).ToList();
        }

        private void btnApplyConfig_Click(object sender, EventArgs e)//应用用户配置的串口参数和报警阈值，并重新连接设备
        {
            try
            {
                configPort = txtPort.Text;
                configBuadRate = int.Parse(txtxBaudRate.Text);
                configVoltageThreshold = double.Parse(txtVoltageThreshold.Text);
                configTemperatureThreshold = double.Parse(txtxTemperatureThreshold.Text);
                if(port!=null&&port.IsOpen)
                {
                    port.Close();
                }
                port = new SerialPort(configPort, configBuadRate, Parity.None, 8, StopBits.One);
                port.ReadTimeout = 1000;
                port.WriteTimeout = 1000;
                port.Open();
                master = ModbusSerialMaster.CreateRtu(port);
                listBox1.Items.Add($"配置已应用:-{DateTime.Now}");
            }
            catch(Exception ex)
            {
                listBox1.Items.Add($"配置应用失败:{ex.Message}");
            }


             
             
        }

         

        private void dtpEnd_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
