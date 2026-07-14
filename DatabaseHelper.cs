using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Data.SQLite;
using System.Linq;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace BatteryMonitor
{
    
}
public class DatabaseHelper
{
    private string connectionString = "Data Source=battery_data.db;version=3;";
    public void InitializeDatabase()//创建了表battery_data,AlarmLog,用途分别为存储数据，存储警报
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            MessageBox.Show("连接数据库");
            conn.Open();
            string sql = " create table if not exists battery_data(id integer primary key autoincrement,timestamp datetime default current_timestamp,voltage real ,current real,temperature real)";
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("创建表成功");
            }
            string alarmSql = "create table if not exists AlarmLog(id integer primary key autoincrement,Timestamp DateTime default current_timestamp,Type text,Value real,Message text)";
            using (var cmd = new SQLiteCommand(alarmSql,conn))
            {
                cmd.ExecuteNonQuery();

            }

        }
    }
    public void InsertData(double voltage, double current, double temperature)//插入一条记录到数据库
    {
        try
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "insert into battery_data(voltage,current,temperature)values(@voltage,@current,@temperature)";
                using (var cmd = new SQLiteCommand(sql, conn))
                { 
                    cmd.Parameters.AddWithValue("@voltage", voltage);
                    cmd.Parameters.AddWithValue("@current", current);
                    cmd.Parameters.AddWithValue("@temperature", temperature);
                    cmd.ExecuteNonQuery();

                }
              
            }
        }
        catch(Exception ex)
        {
            MessageBox.Show("插入数据失败:"+ex.Message );
        }
    }
    public void InsertAlarmLog(string type,double value,string message)//插入一条告警记录到数据库
    {
        try
        {
            using(var conn=new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "insert into AlarmLog(Type,Valus,Message)values(@Type,@Value,@Message)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Value", value);
                    cmd.Parameters.AddWithValue("@Message",message);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch(Exception ex)
        {
            MessageBox.Show("插入报警日志失败:" + ex.Message);
        }
    }
    public List<(DateTime Timestamp, double voltage, double current, double temperature)>GetLatestData(int count =50)//获取最近N条数据记录
    {
        var result = new List<(DateTime Timestamp, double voltage, double current, double temperature)>();
        using(var conn=new SQLiteConnection(connectionString))
        {
            conn.Open();
            string sql = "select timestamp,voltage,current,temperature from battery_data order by id desc limit @count";
            using(var cmd=new SQLiteCommand(sql,conn))
            {
                cmd.Parameters.AddWithValue("@count", count);
                using (var reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        result.Add((reader.GetDateTime(0), reader.GetDouble(1), reader.GetDouble(2), reader.GetDouble(3)));
                    }
                }
            }
        }
        result.Reverse();
        return result;
    }
    public List<(DateTime Timestamp,double voltage,double current,double temperature)>GetDataByTimeRange(DateTime startTime,DateTime endTime)//按照起始时间来查询数据记录
    {
        var result = new List<(DateTime, double, double, double)>();
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string sql = "select Timestamp,voltage,current,temperature from battery_data where Timestamp between @start and @end order by Timestamp desc";
            using (var cmd=new SQLiteCommand(sql,conn))
            {
                cmd.Parameters.AddWithValue("@start", startTime.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@end", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                using (var reader = cmd.ExecuteReader()) 
                {
                    while(reader.Read())
                    {
                        result.Add((reader.GetDateTime(0), reader.GetDouble(1), reader.GetDouble(2), reader.GetDouble(3)));
                    }
                }
            }

        }
        return result; 
    }
    
}