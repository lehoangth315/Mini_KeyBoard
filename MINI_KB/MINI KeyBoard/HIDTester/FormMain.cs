using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using HID;

namespace HIDTester
{
	// Token: 0x02000010 RID: 16
	public partial class FormMain : Form
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002A0C File Offset: 0x00000C0C
		public FormMain()
		{
			this.InitializeComponent();
			this.myHid.DataReceived += this.myhid_DataReceived;
			this.myHid.DeviceRemoved += this.myhid_DeviceRemoved;
			this.MenuList();
			this.KEY_Colour_Init();
			this.Time_Display_Text();
			this.Hide_Dowload_Text();
			this.LayerFunList();
			this.Lanuage_Set_EN();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002B28 File Offset: 0x00000D28
		private void MenuList()
		{
			for (int i = 0; i < this.menuStr.Length; i++)
			{
				Button button = new Button();
				button.Text = this.menuStr[i];
				button.FlatStyle = FlatStyle.Flat;
				button.FlatAppearance.MouseOverBackColor = this.menuMouserOverColor;
				button.FlatAppearance.BorderSize = 0;
				button.Width = this.flowLayoutPanel1.Width;
				button.Height = 40;
				button.Margin = new Padding
				{
					All = 0
				};
				button.MouseClick += this.Btn_OnClick;
				this.flowLayoutPanel1.Controls.Add(button);
				this.flowLayoutPanel1.BackColor = this.menuBackColor;
			}
			new BasicKeys
			{
				Parent = this.splitContainer1.Panel2,
				Dock = DockStyle.Fill
			}.Show();
			FormMain.KeyParam.KEY_Cur_Page = 1;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002C14 File Offset: 0x00000E14
		private void LayerFunList()
		{
			LayerFun layerFun = new LayerFun();
			this.flowLayoutPanel_LayerFun.Controls.Add(layerFun);
			layerFun.Show();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C40 File Offset: 0x00000E40
		private void Btn_OnClick(object sender, MouseEventArgs e)
		{
			string text = (sender as Button).Text;
			if (text == "KEY")
			{
				this.splitContainer1.Panel2.Controls.Clear();
				new BasicKeys
				{
					Parent = this.splitContainer1.Panel2,
					Dock = DockStyle.Fill
				}.Show();
				FormMain.KeyParam.KEY_Cur_Page = 1;
				return;
			}
			if (text == "Ctrl Shift Alt")
			{
				this.splitContainer1.Panel2.Controls.Clear();
				new FunKey
				{
					Parent = this.splitContainer1.Panel2,
					Dock = DockStyle.Fill
				}.Show();
				FormMain.KeyParam.KEY_Cur_Page = 2;
				return;
			}
			if (text == "Multimedia")
			{
				this.splitContainer1.Panel2.Controls.Clear();
				new MULKey
				{
					Parent = this.splitContainer1.Panel2,
					Dock = DockStyle.Fill
				}.Show();
				FormMain.KeyParam.KEY_Cur_Page = 3;
				return;
			}
			if (text == "LED")
			{
				this.splitContainer1.Panel2.Controls.Clear();
				new LEDkey
				{
					Parent = this.splitContainer1.Panel2,
					Dock = DockStyle.Fill
				}.Show();
				this.Key_Clear_Fun();
				FormMain.KeyParam.KEY_Cur_Page = 4;
				return;
			}
			if (!(text == "Mouse"))
			{
				return;
			}
			this.splitContainer1.Panel2.Controls.Clear();
			new MouseKey
			{
				Parent = this.splitContainer1.Panel2,
				Dock = DockStyle.Fill
			}.Show();
			this.Key_Clear_Fun();
			FormMain.KeyParam.KEY_Cur_Page = 5;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002DE5 File Offset: 0x00000FE5
		private void Show_Dowload_Text()
		{
			this.Display_Dowlaod_Char_TM = 20;
			this.label_Dowload_Dsp.Show();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002DFA File Offset: 0x00000FFA
		private void Hide_Dowload_Text()
		{
			this.label_Dowload_Dsp.Hide();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002E08 File Offset: 0x00001008
		private void AutoCheckUsb()
		{
			if (this.WriteMode != 0)
			{
				if (this.WriteMode == 1)
				{
					if (!this.myHidLib.Get_Dev_Sta())
					{
						if (this.myHidLib.Connect_Device())
						{
							this.KeyBoardVersion_Check();
							this.stateLabel.Text = "Connected";
							this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Green);
							return;
						}
						this.stateLabel.Text = "Not Connected";
						this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Red);
						return;
					}
					else
					{
						if (this.myHidLib.Check_Disconnect())
						{
							this.stateLabel.Text = "Connected";
							this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Green);
							return;
						}
						this.stateLabel.Text = "Not Connected";
						this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Red);
					}
				}
				return;
			}
			if (this.myHid.Opened)
			{
				this.stateLabel.Text = "Connected";
				this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Green);
				return;
			}
			ushort num = 4489;
			ushort num2 = 34960;
			if ((int)(this.myHidPtr = this.myHid.OpenDevice(num, num2)) != -1)
			{
				this.KeyBoardVersion_Check();
				this.stateLabel.Text = "Connected";
				this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Green);
				return;
			}
			this.stateLabel.Text = "Not Connected";
			this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Red);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002FE1 File Offset: 0x000011E1
		protected void myhid_DataReceived(object sender, report e)
		{
			this.RecDataBuffer = e.reportBuff;
			new ASCIIEncoding().GetString(this.RecDataBuffer);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00003000 File Offset: 0x00001200
		protected void myhid_DeviceRemoved(object sender, EventArgs e)
		{
			this.stateLabel.Text = "设备移除";
			this.stateLabel.BackColor = (this.stateLabel.BackColor = Color.Red);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000303B File Offset: 0x0000123B
		private void aboutMenu_Click(object sender, EventArgs e)
		{
			Process.Start("http://www.cnblogs.com/hebaichuanyeah/p/4504855.html");
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003048 File Offset: 0x00001248
		private void Time_Display_Text()
		{
			global::System.Timers.Timer timer = new global::System.Timers.Timer();
			timer.Enabled = true;
			timer.Interval = 30.0;
			timer.Start();
			timer.Elapsed += this.Timer1_Elapsed;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000307C File Offset: 0x0000127C
		private void Timer1_Elapsed(object sender, ElapsedEventArgs e)
		{
			this.AutoCheckUsb();
			if (FormMain.KeyParam.PageBet_Inte_Cmd != 0 && FormMain.KeyParam.PageBet_Inte_Cmd == 1)
			{
				FormMain.KeyParam.PageBet_Inte_Cmd = 0;
				this.Key_Clear_Fun();
			}
			int display_Dowlaod_Char_TM = this.Display_Dowlaod_Char_TM;
			this.Display_Dowlaod_Char_TM = display_Dowlaod_Char_TM - 1;
			if (display_Dowlaod_Char_TM == 0)
			{
				this.Hide_Dowload_Text();
			}
			if (FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] != 0)
			{
				string text = "";
				string text2 = "";
				text += FormMain.KeyParam.KeyChar[0];
				text += " ";
				text += FormMain.KeyParam.KeyChar[2];
				text += " ";
				text += FormMain.KeyParam.KeyChar[4];
				text += " ";
				text += FormMain.KeyParam.KeyChar[6];
				text += " ";
				text += FormMain.KeyParam.KeyChar[8];
				this.SetText.Text = text;
				text2 += FormMain.KeyParam.FunKeyChar[0];
				text2 += " ";
				text2 += FormMain.KeyParam.FunKeyChar[1];
				text2 += " ";
				text2 += FormMain.KeyParam.FunKeyChar[2];
				text2 += " ";
				text2 += FormMain.KeyParam.FunKeyChar[3];
				this.SetFunText.Text = text2;
				return;
			}
			string text3 = "";
			string text4 = "";
			this.SetText.Text = text3;
			this.SetFunText.Text = text4;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000031F0 File Offset: 0x000013F0
		private void KeyBoardVersion_Check()
		{
			byte[] array = new byte[65];
			FormMain.KeyParam.ReportID = 0;
			array[0] = 0;
			array[1] = 0;
			if (this.WriteMode != 0)
			{
				if (this.WriteMode == 1)
				{
					FormMain.KeyParam.ReportID = 3;
					if (this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array))
					{
						FormMain.KeyParam.ReportID = 3;
						return;
					}
					FormMain.KeyParam.ReportID = 0;
					if (this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array))
					{
						FormMain.KeyParam.ReportID = 0;
						return;
					}
					FormMain.KeyParam.ReportID = 2;
					if (this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array))
					{
						FormMain.KeyParam.ReportID = 2;
						return;
					}
				}
				return;
			}
			report report = new report(FormMain.KeyParam.ReportID, array);
			if ((byte)this.myHid.Write(report) == 0)
			{
				FormMain.KeyParam.ReportID = 0;
				return;
			}
			FormMain.KeyParam.ReportID = 2;
			report = new report(FormMain.KeyParam.ReportID, array);
			if ((byte)this.myHid.Write(report) == 0)
			{
				FormMain.KeyParam.ReportID = 2;
				return;
			}
			FormMain.KeyParam.ReportID = 3;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000032D8 File Offset: 0x000014D8
		private void Send_WriteFlash_Cmd()
		{
			byte[] array = new byte[65];
			array[0] = 170;
			array[1] = 170;
			if (this.WriteMode != 0)
			{
				if (this.WriteMode == 1)
				{
					if (this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array))
					{
						if (FormMain.KeyParam.Language_Set == 0)
						{
							this.label_Dowload_Dsp.Text = "Download success";
						}
						else if (FormMain.KeyParam.Language_Set == 1)
						{
							this.label_Dowload_Dsp.Text = "下载成功";
						}
						this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Green);
						this.Show_Dowload_Text();
						return;
					}
					if (FormMain.KeyParam.Language_Set == 0)
					{
						this.label_Dowload_Dsp.Text = "Download failed";
					}
					else if (FormMain.KeyParam.Language_Set == 1)
					{
						this.label_Dowload_Dsp.Text = "下载失败";
					}
					this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Red);
					this.Show_Dowload_Text();
				}
				return;
			}
			report report = new report(FormMain.KeyParam.ReportID, array);
			if ((byte)this.myHid.Write(report) == 0)
			{
				if (FormMain.KeyParam.Language_Set == 0)
				{
					this.label_Dowload_Dsp.Text = "Download success";
				}
				else if (FormMain.KeyParam.Language_Set == 1)
				{
					this.label_Dowload_Dsp.Text = "下载成功";
				}
				this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Green);
				this.Show_Dowload_Text();
				return;
			}
			if (FormMain.KeyParam.Language_Set == 0)
			{
				this.label_Dowload_Dsp.Text = "Download failed";
			}
			else if (FormMain.KeyParam.Language_Set == 1)
			{
				this.label_Dowload_Dsp.Text = "下载失败";
			}
			this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Red);
			this.Show_Dowload_Text();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000349C File Offset: 0x0000169C
		private void Send_WriteFlashLED_Cmd()
		{
			byte[] array = new byte[65];
			array[0] = 170;
			array[1] = 161;
			if (this.WriteMode != 0)
			{
				if (this.WriteMode == 1)
				{
					if (this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array))
					{
						if (FormMain.KeyParam.Language_Set == 0)
						{
							this.label_Dowload_Dsp.Text = "Download success";
						}
						else if (FormMain.KeyParam.Language_Set == 1)
						{
							this.label_Dowload_Dsp.Text = "下载成功";
						}
						this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Green);
						this.Show_Dowload_Text();
						return;
					}
					if (FormMain.KeyParam.Language_Set == 0)
					{
						this.label_Dowload_Dsp.Text = "Download failed";
					}
					else if (FormMain.KeyParam.Language_Set == 1)
					{
						this.label_Dowload_Dsp.Text = "下载失败";
					}
					this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Red);
					this.Show_Dowload_Text();
				}
				return;
			}
			report report = new report(FormMain.KeyParam.ReportID, array);
			if ((byte)this.myHid.Write(report) == 0)
			{
				if (FormMain.KeyParam.Language_Set == 0)
				{
					this.label_Dowload_Dsp.Text = "Download success";
				}
				else if (FormMain.KeyParam.Language_Set == 1)
				{
					this.label_Dowload_Dsp.Text = "下载成功";
				}
				this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Green);
				this.Show_Dowload_Text();
				return;
			}
			if (FormMain.KeyParam.Language_Set == 0)
			{
				this.label_Dowload_Dsp.Text = "Download failed";
			}
			else if (FormMain.KeyParam.Language_Set == 1)
			{
				this.label_Dowload_Dsp.Text = "下载失败";
			}
			this.label_Dowload_Dsp.BackColor = (this.label_Dowload_Dsp.BackColor = Color.Red);
			this.Show_Dowload_Text();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003660 File Offset: 0x00001860
		private void Send_SwLayer()
		{
			byte[] array = new byte[65];
			array[0] = 161;
			array[1] = FormMain.KeyParam.KEY_Cur_Layer;
			if (array[1] == 0)
			{
				array[1] = 1;
			}
			if (this.WriteMode == 0)
			{
				report report = new report(FormMain.KeyParam.ReportID, array);
				byte b = (byte)this.myHid.Write(report);
				return;
			}
			if (this.WriteMode == 1)
			{
				this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000036CC File Offset: 0x000018CC
		private void Download_Click(object sender, EventArgs e)
		{
			byte[] array = new byte[65];
			if (!this.myHidLib.Get_Dev_Sta())
			{
				return;
			}
			array[0] = FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum];
			if (array[0] == 0)
			{
				return;
			}
			if (FormMain.KeyParam.ReportID == 0)
			{
				byte[] array2 = array;
				int num = 1;
				byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
				byte keyType_Num = FormMain.KeyParam.KeyType_Num;
				array2[num] = (data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] & 15);
			}
			else
			{
				this.Send_SwLayer();
				array[1] = FormMain.KeyParam.KEY_Cur_Layer;
				byte[] array3 = array;
				int num2 = 1;
				array3[num2] = (byte)(array3[num2] << 4);
				byte[] array4 = array;
				int num3 = 1;
				array4[num3] |= FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num];
			}
			if ((FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num] & 15) == 1)
			{
				array[2] = FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyGroupCharNum];
				for (byte b = 0; b <= FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyGroupCharNum]; b += 1)
				{
					array[3] = b;
					switch (b)
					{
					case 0:
						array[4] = FormMain.KeyParam.Data_Send_Buff[4];
						array[5] = 0;
						break;
					case 1:
						array[4] = FormMain.KeyParam.Data_Send_Buff[4];
						array[5] = FormMain.KeyParam.Data_Send_Buff[5];
						break;
					case 2:
						array[4] = FormMain.KeyParam.Data_Send_Buff[6];
						array[5] = FormMain.KeyParam.Data_Send_Buff[7];
						break;
					case 3:
						array[4] = FormMain.KeyParam.Data_Send_Buff[8];
						array[5] = FormMain.KeyParam.Data_Send_Buff[9];
						break;
					case 4:
						array[4] = FormMain.KeyParam.Data_Send_Buff[10];
						array[5] = FormMain.KeyParam.Data_Send_Buff[11];
						break;
					case 5:
						array[4] = FormMain.KeyParam.Data_Send_Buff[12];
						array[5] = FormMain.KeyParam.Data_Send_Buff[13];
						break;
					}
					if (this.WriteMode == 0)
					{
						report report = new report(FormMain.KeyParam.ReportID, array);
						this.myHid.Write(report);
					}
					else if (this.WriteMode == 1)
					{
						this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array);
					}
				}
				this.Send_WriteFlash_Cmd();
				return;
			}
			if ((FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num] & 15) == 2)
			{
				array[2] = FormMain.KeyParam.Data_Send_Buff[5];
				array[3] = FormMain.KeyParam.Data_Send_Buff[6];
				if (this.WriteMode == 0)
				{
					report report = new report(FormMain.KeyParam.ReportID, array);
					this.myHid.Write(report);
				}
				else if (this.WriteMode == 1)
				{
					this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array);
				}
				this.Send_WriteFlash_Cmd();
				return;
			}
			if ((FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num] & 15) == 8)
			{
				array[2] = FormMain.KeyParam.Data_Send_Buff[2];
				if (this.WriteMode == 0)
				{
					report report = new report(FormMain.KeyParam.ReportID, array);
					this.myHid.Write(report);
				}
				else if (this.WriteMode == 1)
				{
					this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array);
				}
				this.Send_WriteFlashLED_Cmd();
				return;
			}
			if ((FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num] & 15) == 3)
			{
				array[2] = FormMain.KeyParam.Data_Send_Buff[5];
				array[3] = FormMain.KeyParam.Data_Send_Buff[6];
				array[4] = FormMain.KeyParam.Data_Send_Buff[7];
				array[5] = FormMain.KeyParam.Data_Send_Buff[8];
				array[6] = FormMain.KeyParam.Data_Send_Buff[9];
				if (this.WriteMode == 0)
				{
					report report = new report(FormMain.KeyParam.ReportID, array);
					this.myHid.Write(report);
				}
				else if (this.WriteMode == 1)
				{
					this.myHidLib.WriteDevice(FormMain.KeyParam.ReportID, array);
				}
				this.Send_WriteFlash_Cmd();
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000039DA File Offset: 0x00001BDA
		private void Key_Clear_Click(object sender, EventArgs e)
		{
			this.Key_Clear_Fun();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000039E2 File Offset: 0x00001BE2
		private void Key_Clear_Fun()
		{
			this.Clear_Key_Char();
			this.Set_Key_Init();
			this.KEY_Colour_Init();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003A04 File Offset: 0x00001C04
		private void Clear_Key_Char()
		{
			for (int i = 0; i < 100; i++)
			{
				FormMain.KeyParam.KeyChar[i] = null;
				FormMain.KeyParam.FunKeyChar[i] = null;
				FormMain.KeyParam.FunKEY_Char_Num = 0;
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003A38 File Offset: 0x00001C38
		private void Set_Key_Init()
		{
			FormMain.KeyParam.KEY_Char_Num = 5;
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyType_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeyGroupCharNum] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyValNum] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.Key_Fun_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 5)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 6)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 7)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 8)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 9)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 10)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 11)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 12)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 13)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 14)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 15)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 16)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 17)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 18)] = 0;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003B90 File Offset: 0x00001D90
		private void KEY_Colour_Init()
		{
			int num = 152;
			int num2 = 251;
			int num3 = 152;
			this.KEY1.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY2.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY3.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY4.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY5.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY6.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY7.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY8.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY9.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY10.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY11.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY12.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY13.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY14.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY15.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY16.BackColor = Color.FromArgb(num, num2, num3);
			this.K1_Left.BackColor = Color.FromArgb(num, num2, num3);
			this.K1_Centre.BackColor = Color.FromArgb(num, num2, num3);
			this.K1_Right.BackColor = Color.FromArgb(num, num2, num3);
			this.K2_Left.BackColor = Color.FromArgb(num, num2, num3);
			this.K2_Centre.BackColor = Color.FromArgb(num, num2, num3);
			this.K2_Right.BackColor = Color.FromArgb(num, num2, num3);
			this.K3_Left.BackColor = Color.FromArgb(num, num2, num3);
			this.K3_Centre.BackColor = Color.FromArgb(num, num2, num3);
			this.K3_Right.BackColor = Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003D8C File Offset: 0x00001F8C
		private void KEY1_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 1;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY1.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003DDC File Offset: 0x00001FDC
		private void KEY2_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 2;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY2.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003E2C File Offset: 0x0000202C
		private void KEY3_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 3;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY3.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003E7C File Offset: 0x0000207C
		private void KEY4_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 4;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY4.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003ECC File Offset: 0x000020CC
		private void KEY5_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 5;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY5.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003F1C File Offset: 0x0000211C
		private void KEY6_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 6;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY6.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003F6C File Offset: 0x0000216C
		private void KEY7_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 7;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY7.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003FBC File Offset: 0x000021BC
		private void KEY8_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 8;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY8.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000400C File Offset: 0x0000220C
		private void KEY9_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 9;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY9.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000405C File Offset: 0x0000225C
		private void KEY10_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 10;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY10.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000040AC File Offset: 0x000022AC
		private void KEY11_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 11;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY11.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000040FC File Offset: 0x000022FC
		private void KEY12_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 12;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.KEY12.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000414C File Offset: 0x0000234C
		private void K1_Left_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 13;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K1_Left.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000419C File Offset: 0x0000239C
		private void K1_Centre_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 14;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K1_Centre.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000041EC File Offset: 0x000023EC
		private void K1_Right_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 15;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K1_Right.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000423C File Offset: 0x0000243C
		private void K2_Left_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 16;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K2_Left.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000428C File Offset: 0x0000248C
		private void K2_Centre_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 17;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K2_Centre.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000042DC File Offset: 0x000024DC
		private void K2_Right_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.KEY_Cur_Page == 4)
			{
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 18;
			this.Set_Key_Init();
			this.Clear_Key_Char();
			this.KEY_Colour_Init();
			this.K2_Right.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000432A File Offset: 0x0000252A
		private void FormMain_Load(object sender, EventArgs e)
		{
			this.asc.controllInitializeSize(this);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00004338 File Offset: 0x00002538
		private void MainPage_SizeChanged(object sender, EventArgs e)
		{
			this.asc.controlAutoSize(this);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004346 File Offset: 0x00002546
		private void Lanuage_Set_ZH()
		{
			Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("zh-CN");
			this.ApplyResource();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004362 File Offset: 0x00002562
		private void Lanuage_Set_EN()
		{
			Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
			this.ApplyResource();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004380 File Offset: 0x00002580
		private void ApplyResource()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FormMain));
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				componentResourceManager.ApplyResources(control, control.Name);
			}
			base.ResumeLayout(false);
			base.PerformLayout();
			componentResourceManager.ApplyResources(this, "$this");
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004408 File Offset: 0x00002608
		private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004408 File Offset: 0x00002608
		private void SetFunText_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004408 File Offset: 0x00002608
		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x04000052 RID: 82
		private ushort WriteMode = 1;

		// Token: 0x04000053 RID: 83
		private Hid myHid = new Hid();

		// Token: 0x04000054 RID: 84
		private IntPtr myHidPtr;

		// Token: 0x04000055 RID: 85
		private AutoSizeFormClass asc = new AutoSizeFormClass();

		// Token: 0x04000056 RID: 86
		private HidLib myHidLib = new HidLib();

		// Token: 0x04000057 RID: 87
		private byte[] RecDataBuffer = new byte[90];

		// Token: 0x04000058 RID: 88
		private int Display_Dowlaod_Char_TM;

		// Token: 0x04000059 RID: 89
		private readonly Color menuBackColor = Color.FromArgb(200, 200, 169);

		// Token: 0x0400005A RID: 90
		private readonly Color menuMouserOverColor = Color.FromArgb(230, 206, 172);

		// Token: 0x0400005B RID: 91
		private readonly string[] menuStr = new string[] { "KEY", "Ctrl Shift Alt", "Multimedia", "LED", "Mouse", "" };

		// Token: 0x0400005C RID: 92
		private Dictionary<string, Form> menuDic = new Dictionary<string, Form>();

		// Token: 0x0200001E RID: 30
		public class KeyParam
		{
			// Token: 0x0400013D RID: 317
			public static byte[] Data_Send_Buff = new byte[65];

			// Token: 0x0400013E RID: 318
			public static byte KeySet_KeyNum = 0;

			// Token: 0x0400013F RID: 319
			public static byte KeyType_Num = 1;

			// Token: 0x04000140 RID: 320
			public static byte KeyGroupCharNum = 2;

			// Token: 0x04000141 RID: 321
			public static byte KeySet_KeyValNum = 3;

			// Token: 0x04000142 RID: 322
			public static byte Key_Fun_Num = 4;

			// Token: 0x04000143 RID: 323
			public static byte KEY_Char_Num = 5;

			// Token: 0x04000144 RID: 324
			public static byte PageBet_Inte_Cmd = 0;

			// Token: 0x04000145 RID: 325
			public static string[] KeyChar = new string[100];

			// Token: 0x04000146 RID: 326
			public static string[] FunKeyChar = new string[100];

			// Token: 0x04000147 RID: 327
			public static byte FunKEY_Char_Num = 0;

			// Token: 0x04000148 RID: 328
			public static byte ReportID = 0;

			// Token: 0x04000149 RID: 329
			public static byte KEY_Cur_Layer = 1;

			// Token: 0x0400014A RID: 330
			public static byte KEY_Cur_Page = 1;

			// Token: 0x0400014B RID: 331
			public static byte Language_Set = 0;
		}
	}
}
