/*
 * Created by SharpDevelop.
 * User: kdryl
 * Date: 26.11.2026
 * Time: 10:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace SerialPortGui
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
			this.button2 = new System.Windows.Forms.Button();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.label7 = new System.Windows.Forms.Label();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.button6 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.SuspendLayout();
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(216, 45);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 22);
			this.textBox1.TabIndex = 0;
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(160, 44);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(50, 23);
			this.label1.TabIndex = 1;
			this.label1.Text = "COM No";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(336, 45);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(82, 59);
			this.button1.TabIndex = 2;
			this.button1.Text = "OPEN PORT";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			// 
			// textBox2
			// 
			this.textBox2.Location = new System.Drawing.Point(216, 82);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(100, 22);
			this.textBox2.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(144, 81);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(66, 23);
			this.label2.TabIndex = 4;
			this.label2.Text = "baudrate";
			// 
			// serialPort1
			// 
			this.serialPort1.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.SerialPort1DataReceived);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(424, 45);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(82, 59);
			this.button2.TabIndex = 5;
			this.button2.Text = "CLOSE PORT";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.Button2Click);
			// 
			// textBox3
			// 
			this.textBox3.Location = new System.Drawing.Point(216, 152);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(151, 22);
			this.textBox3.TabIndex = 6;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(131, 151);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(79, 23);
			this.label3.TabIndex = 7;
			this.label3.Text = "Outgoing";
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(373, 152);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(82, 26);
			this.button3.TabIndex = 8;
			this.button3.Text = "Send";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.Button3Click);
			// 
			// textBox4
			// 
			this.textBox4.Location = new System.Drawing.Point(216, 189);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(151, 22);
			this.textBox4.TabIndex = 9;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(131, 189);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(79, 23);
			this.label4.TabIndex = 10;
			this.label4.Text = "Incoming";
			// 
			// textBox5
			// 
			this.textBox5.Location = new System.Drawing.Point(216, 243);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(100, 22);
			this.textBox5.TabIndex = 11;
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(322, 241);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(82, 26);
			this.button4.TabIndex = 12;
			this.button4.Text = "Update";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.Button4Click);
			// 
			// button5
			// 
			this.button5.Location = new System.Drawing.Point(322, 284);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(82, 26);
			this.button5.TabIndex = 13;
			this.button5.Text = "Update";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(this.Button5Click);
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(171, 243);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(39, 23);
			this.label5.TabIndex = 14;
			this.label5.Text = "Time";
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(98, 283);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(112, 23);
			this.label6.TabIndex = 15;
			this.label6.Text = "PC Time";
			// 
			// textBox6
			// 
			this.textBox6.Enabled = false;
			this.textBox6.Location = new System.Drawing.Point(216, 284);
			this.textBox6.Name = "textBox6";
			this.textBox6.ReadOnly = true;
			this.textBox6.Size = new System.Drawing.Size(100, 22);
			this.textBox6.TabIndex = 16;
			// 
			// timer1
			// 
			this.timer1.Enabled = true;
			this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
			// 
			// label7
			// 
			this.label7.Location = new System.Drawing.Point(120, 323);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(90, 23);
			this.label7.TabIndex = 17;
			this.label7.Text = "Temperature";
			this.label7.Click += new System.EventHandler(this.Label7Click);
			// 
			// textBox7
			// 
			this.textBox7.Enabled = false;
			this.textBox7.Location = new System.Drawing.Point(216, 320);
			this.textBox7.Name = "textBox7";
			this.textBox7.ReadOnly = true;
			this.textBox7.Size = new System.Drawing.Size(100, 22);
			this.textBox7.TabIndex = 18;
			// 
			// button6
			// 
			this.button6.Location = new System.Drawing.Point(322, 318);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(82, 26);
			this.button6.TabIndex = 19;
			this.button6.Text = "Get";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(this.Button6Click);
			// 
			// panel1
			// 
			this.panel1.Location = new System.Drawing.Point(545, 45);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(501, 281);
			this.panel1.TabIndex = 20;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1161, 372);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.button6);
			this.Controls.Add(this.textBox7);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.textBox6);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.button5);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.textBox5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.textBox4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.textBox3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.textBox2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.textBox1);
			this.Name = "MainForm";
			this.Text = "Serial Port GUI";
			this.Load += new System.EventHandler(this.MainFormLoad);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.TextBox textBox7;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.TextBox textBox6;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.TextBox textBox5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox textBox4;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.Button button2;
		private System.IO.Ports.SerialPort serialPort1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox textBox1;
		
		void TextBox2TextChanged(object sender, System.EventArgs e)
		{
			
		}
	}
}
