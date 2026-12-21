/*
 * Created by SharpDevelop.
 * User: kdryl
 * Date: 26.11.2026
 * Time: 10:27
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Text;

namespace SerialPortGui
{
	public partial class MainForm : Form
	{
		StringBuilder buffer = new StringBuilder();
		
		public MainForm()
		{
			InitializeComponent();
			
			textBox1.Text = "COM10";
			textBox2.Text = "9600";
			textBox3.Text = "Hello World";
			textBox5.Text = "12:00:00";
		}
		string receivedData;
		
		void Button1Click(object sender, EventArgs e)
		{
			try {
				if (serialPort1.IsOpen != true) {
					serialPort1.PortName = textBox1.Text;
					serialPort1.BaudRate = Convert.ToInt32(textBox2.Text);
					serialPort1.Open();
					MessageBox.Show("Port opened");
				} else {
					MessageBox.Show("Already open!");
				}
			} catch (Exception ex) {
				MessageBox.Show("Error: " + ex.Message);
			}
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			try {
				if (serialPort1.IsOpen == true) {
					serialPort1.Close();
					MessageBox.Show("Port closed.");
				} else {
					MessageBox.Show("Already closed!");
				}
			} catch (Exception ex) {
				MessageBox.Show("Error: " + ex.Message);
			}
		}
		
		void Send(string text) {
			textBox4.Text = "";
			try {
				if (serialPort1.IsOpen == true) {
					serialPort1.Write(text);
				}
			} catch (Exception ex) {
				MessageBox.Show("Error: " + ex.Message);
			}
		}
		
		void Button3Click(object sender, EventArgs e)
		{
			Send("*" + textBox3.Text + "=");
		}
		
		void SerialPort1DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
		{
			try {
				string chunk = serialPort1.ReadExisting();
				this.BeginInvoke(new Action<string>(ProcessData), chunk);
			} catch { }
		}
		
		void ProcessData(string chunk)
		{
			textBox4.AppendText(chunk);
			
			buffer.Append(chunk);
			string all = buffer.ToString();
			int idx;
			while ((idx = all.IndexOf('\n')) >= 0) {
				ProcessLine(all.Substring(0, idx).Trim());
				all = all.Substring(idx + 1);
			}
			buffer.Clear();
			buffer.Append(all);
		}
		
		void ProcessLine(string line)
		{
			if (!line.StartsWith("T:")) return;
			
			string[] p = line.Substring(2).Split(',');   // "27,2010" -> "27" and "2010"
			int value, raw;
			if (p.Length != 2 || !int.TryParse(p[0], out value) || !int.TryParse(p[1], out raw)) return;
			
			textBox7.Text = value + " °C  (" + raw + ")";   // degrees and raw ADC value
		}
		
		void displayText(object sender, EventArgs e)
		{
			textBox4.Text = textBox4.Text + receivedData;
		}
		
		void Button4Click(object sender, EventArgs e)
		{
			string[] p = textBox5.Text.Trim().Split(':');
			int hour, minute, second;
			
			if (p.Length != 3 ||
			    !int.TryParse(p[0], out hour) || !int.TryParse(p[1], out minute) || !int.TryParse(p[2], out second) ||
			    hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59)
			{
				MessageBox.Show("Invalid time! Example: 1:31:31 or 01:31:31");
				return;
			}
			
			string time = hour.ToString("00") + ":" + minute.ToString("00") + ":" + second.ToString("00");
			Send("!" + time + "=");
		}
		
		void Button5Click(object sender, EventArgs e)
		{
			Send("!" + textBox6.Text + "=");
		}
		
		void Timer1Tick(object sender, EventArgs e)
		{
			textBox6.Text = DateTime.Now.ToString("HH:mm:ss");
		}
		
		void MainFormLoad(object sender, EventArgs e) { }
		void Label7Click(object sender, EventArgs e) { }
		void TextBox7TextChanged(object sender, EventArgs e) { }
		
		void Button6Click(object sender, EventArgs e)   // Get Temperature
		{
			Send("?");
		}
	}
}