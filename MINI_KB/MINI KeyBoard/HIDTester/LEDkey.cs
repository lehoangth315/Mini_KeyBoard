using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000013 RID: 19
	public class LEDkey : UserControl
	{
		// Token: 0x06000069 RID: 105 RVA: 0x0000552C File Offset: 0x0000372C
		public LEDkey()
		{
			this.InitializeComponent();
			this.KEY_Colour_Init();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005540 File Offset: 0x00003740
		private void KEY_Colour_Init()
		{
			int num = 152;
			int num2 = 251;
			int num3 = 152;
			this.KEY_LEDMode0.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_LEDMode1.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_LEDMode2.BackColor = Color.FromArgb(num, num2, num3);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005598 File Offset: 0x00003798
		private void LEDGeneral_Char_Set()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 8;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000055B0 File Offset: 0x000037B0
		private void KEY_LEDMode0_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 176;
			this.LEDGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[2] = 0;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_LEDMode0.Text;
			this.KEY_Colour_Init();
			this.KEY_LEDMode0.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005614 File Offset: 0x00003814
		private void KEY_LEDMode1_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 176;
			this.LEDGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[2] = 1;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_LEDMode1.Text;
			this.KEY_Colour_Init();
			this.KEY_LEDMode1.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005678 File Offset: 0x00003878
		private void KEY_LEDMode2_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KeySet_KeyNum] = 176;
			this.LEDGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[2] = 2;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_LEDMode2.Text;
			this.KEY_Colour_Init();
			this.KEY_LEDMode2.BackColor = Color.FromArgb(255, 48, 48);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000056DA File Offset: 0x000038DA
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000056FC File Offset: 0x000038FC
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(LEDkey));
			this.KEY_LEDMode0 = new Button();
			this.KEY_LEDMode1 = new Button();
			this.KEY_LEDMode2 = new Button();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.KEY_LEDMode0, "KEY_LEDMode0");
			this.KEY_LEDMode0.Name = "KEY_LEDMode0";
			this.KEY_LEDMode0.UseVisualStyleBackColor = true;
			this.KEY_LEDMode0.Click += this.KEY_LEDMode0_Click;
			componentResourceManager.ApplyResources(this.KEY_LEDMode1, "KEY_LEDMode1");
			this.KEY_LEDMode1.Name = "KEY_LEDMode1";
			this.KEY_LEDMode1.UseVisualStyleBackColor = true;
			this.KEY_LEDMode1.Click += this.KEY_LEDMode1_Click;
			componentResourceManager.ApplyResources(this.KEY_LEDMode2, "KEY_LEDMode2");
			this.KEY_LEDMode2.Name = "KEY_LEDMode2";
			this.KEY_LEDMode2.UseVisualStyleBackColor = true;
			this.KEY_LEDMode2.Click += this.KEY_LEDMode2_Click;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.KEY_LEDMode2);
			base.Controls.Add(this.KEY_LEDMode1);
			base.Controls.Add(this.KEY_LEDMode0);
			base.Name = "LEDkey";
			base.ResumeLayout(false);
		}

		// Token: 0x0400008C RID: 140
		private IContainer components;

		// Token: 0x0400008D RID: 141
		private Button KEY_LEDMode0;

		// Token: 0x0400008E RID: 142
		private Button KEY_LEDMode1;

		// Token: 0x0400008F RID: 143
		private Button KEY_LEDMode2;
	}
}
