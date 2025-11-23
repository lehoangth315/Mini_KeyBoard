using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000017 RID: 23
	public class FunKey : UserControl
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x0000AD21 File Offset: 0x00008F21
		public FunKey()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000AD2F File Offset: 0x00008F2F
		private void FunGeneral_Char_Set()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000AD53 File Offset: 0x00008F53
		private void KEY_Ctrl_left_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000AD82 File Offset: 0x00008F82
		private void KEY_Shift_left_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000ADB1 File Offset: 0x00008FB1
		private void KEY_ALT_Left_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		private void KEY_Win_left_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 8;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000AE0F File Offset: 0x0000900F
		private void KEY_Ctrl_Right_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 16;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000AE3F File Offset: 0x0000903F
		private void KEY_Shift_right_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 32;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000AE6F File Offset: 0x0000906F
		private void KEY_ALT_Right_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 64;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000AE9F File Offset: 0x0000909F
		private void KEY_Win_Right_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 128;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000AED4 File Offset: 0x000090D4
		private void KEY_ctrl_alt_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000AF3C File Offset: 0x0000913C
		private void KEY_Ctrl_Shift_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000AFA4 File Offset: 0x000091A4
		private void KEY_Alt_Shift_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000B00C File Offset: 0x0000920C
		private void KEY_Shift_Win_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 8;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000B074 File Offset: 0x00009274
		private void KEY_Ctrl_Shift_Alt_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff3 = FormMain.KeyParam.Data_Send_Buff;
			byte b3 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff3[(int)b3] = data_Send_Buff3[(int)b3] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000B108 File Offset: 0x00009308
		private void KEY_Ctrl_Alt_Win_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff3 = FormMain.KeyParam.Data_Send_Buff;
			byte b3 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff3[(int)b3] = data_Send_Buff3[(int)b3] | 8;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000B19C File Offset: 0x0000939C
		private void KEY_Ctrl_Alt_Shift_Win_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte b2 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff2[(int)b2] = data_Send_Buff2[(int)b2] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff3 = FormMain.KeyParam.Data_Send_Buff;
			byte b3 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff3[(int)b3] = data_Send_Buff3[(int)b3] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			this.FunGeneral_Char_Set();
			byte[] data_Send_Buff4 = FormMain.KeyParam.Data_Send_Buff;
			byte b4 = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff4[(int)b4] = data_Send_Buff4[(int)b4] | 8;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			this.FunGeneral_Char_Set();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000B25D File Offset: 0x0000945D
		private void ShiftGeneral_Char_Set()
		{
			if (FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num - 1)] != 0)
			{
				FormMain.KeyParam.KEY_Char_Num += 2;
			}
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 2;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000B294 File Offset: 0x00009494
		private void ShiftGeneral_Char_Set2()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 1;
			FormMain.KeyParam.KEY_Char_Num += 2;
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyGroupCharNum = FormMain.KeyParam.KeyGroupCharNum;
			data_Send_Buff2[(int)keyGroupCharNum] = data_Send_Buff2[(int)keyGroupCharNum] + 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000B2E5 File Offset: 0x000094E5
		private void KEY_Shift_And_1_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 53;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_1.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000B318 File Offset: 0x00009518
		private void KEY_Shift_And_2_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 30;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_2.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000B34B File Offset: 0x0000954B
		private void KEY_Shift_And_3_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 31;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_3.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000B37E File Offset: 0x0000957E
		private void KEY_Shift_And_4_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 32;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_4.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000B3B1 File Offset: 0x000095B1
		private void KEY_Shift_And_5_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 33;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_5.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000B3E4 File Offset: 0x000095E4
		private void KEY_Shift_And_6_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 34;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_6.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000B417 File Offset: 0x00009617
		private void KEY_Shift_And_7_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 35;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_7.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000B44A File Offset: 0x0000964A
		private void KEY_Shift_And_8_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 36;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_8.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000B47D File Offset: 0x0000967D
		private void KEY_Shift_And_9_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 37;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_9.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000B4B0 File Offset: 0x000096B0
		private void KEY_Shift_And_10_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 38;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_10.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000B4E3 File Offset: 0x000096E3
		private void KEY_Shift_And_11_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 39;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_11.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000B516 File Offset: 0x00009716
		private void KEY_Shift_And_12_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 45;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_12.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000B549 File Offset: 0x00009749
		private void KEY_Shift_And_13_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 46;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_13.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000B57C File Offset: 0x0000977C
		private void KEY_Shift_And_14_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 47;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_14.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000B5AF File Offset: 0x000097AF
		private void KEY_Shift_And_15_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 48;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_15.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000B5E2 File Offset: 0x000097E2
		private void KEY_Shift_And_16_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 49;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_16.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000B615 File Offset: 0x00009815
		private void KEY_Shift_And_17_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 51;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_17.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000B648 File Offset: 0x00009848
		private void KEY_Shift_And_18_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 52;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_18.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000B67B File Offset: 0x0000987B
		private void KEY_Shift_And_19_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 54;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_19.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000B6AE File Offset: 0x000098AE
		private void KEY_Shift_And_20_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 55;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_20.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000B6E1 File Offset: 0x000098E1
		private void KEY_Shift_And_21_Click(object sender, EventArgs e)
		{
			this.ShiftGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 56;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Shift_And_21.Text;
			this.ShiftGeneral_Char_Set2();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000B714 File Offset: 0x00009914
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000B734 File Offset: 0x00009934
		private void InitializeComponent()
		{
			this.KEY_Ctrl_left = new Button();
			this.KEY_Shift_left = new Button();
			this.KEY_ALT_Left = new Button();
			this.KEY_ALT_Right = new Button();
			this.KEY_Shift_right = new Button();
			this.KEY_Ctrl_Right = new Button();
			this.KEY_Win_left = new Button();
			this.KEY_Win_Right = new Button();
			this.KEY_ctrl_alt = new Button();
			this.KEY_Ctrl_Shift = new Button();
			this.KEY_Alt_Shift = new Button();
			this.KEY_Ctrl_Shift_Alt = new Button();
			this.KEY_Ctrl_Alt_Win = new Button();
			this.KEY_Shift_Win = new Button();
			this.KEY_Ctrl_Alt_Shift_Win = new Button();
			this.KEY_Shift_And_1 = new Button();
			this.KEY_Shift_And_2 = new Button();
			this.KEY_Shift_And_3 = new Button();
			this.KEY_Shift_And_4 = new Button();
			this.KEY_Shift_And_5 = new Button();
			this.KEY_Shift_And_6 = new Button();
			this.KEY_Shift_And_7 = new Button();
			this.KEY_Shift_And_8 = new Button();
			this.KEY_Shift_And_9 = new Button();
			this.KEY_Shift_And_10 = new Button();
			this.KEY_Shift_And_11 = new Button();
			this.KEY_Shift_And_12 = new Button();
			this.KEY_Shift_And_13 = new Button();
			this.KEY_Shift_And_14 = new Button();
			this.KEY_Shift_And_15 = new Button();
			this.KEY_Shift_And_16 = new Button();
			this.KEY_Shift_And_17 = new Button();
			this.KEY_Shift_And_18 = new Button();
			this.KEY_Shift_And_19 = new Button();
			this.KEY_Shift_And_20 = new Button();
			this.KEY_Shift_And_21 = new Button();
			base.SuspendLayout();
			this.KEY_Ctrl_left.Location = new Point(3, 3);
			this.KEY_Ctrl_left.Name = "KEY_Ctrl_left";
			this.KEY_Ctrl_left.Size = new Size(94, 23);
			this.KEY_Ctrl_left.TabIndex = 69;
			this.KEY_Ctrl_left.Text = "Ctrl+";
			this.KEY_Ctrl_left.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_left.Click += this.KEY_Ctrl_left_Click;
			this.KEY_Shift_left.Location = new Point(206, 3);
			this.KEY_Shift_left.Name = "KEY_Shift_left";
			this.KEY_Shift_left.Size = new Size(97, 23);
			this.KEY_Shift_left.TabIndex = 70;
			this.KEY_Shift_left.Text = "Shift+";
			this.KEY_Shift_left.UseVisualStyleBackColor = true;
			this.KEY_Shift_left.Click += this.KEY_Shift_left_Click;
			this.KEY_ALT_Left.Location = new Point(103, 3);
			this.KEY_ALT_Left.Name = "KEY_ALT_Left";
			this.KEY_ALT_Left.Size = new Size(97, 23);
			this.KEY_ALT_Left.TabIndex = 71;
			this.KEY_ALT_Left.Text = "Alt+";
			this.KEY_ALT_Left.UseVisualStyleBackColor = true;
			this.KEY_ALT_Left.Click += this.KEY_ALT_Left_Click;
			this.KEY_ALT_Right.Location = new Point(103, 32);
			this.KEY_ALT_Right.Name = "KEY_ALT_Right";
			this.KEY_ALT_Right.Size = new Size(97, 23);
			this.KEY_ALT_Right.TabIndex = 72;
			this.KEY_ALT_Right.Text = "Right Alt+";
			this.KEY_ALT_Right.UseVisualStyleBackColor = true;
			this.KEY_ALT_Right.Click += this.KEY_ALT_Right_Click;
			this.KEY_Shift_right.Location = new Point(206, 32);
			this.KEY_Shift_right.Name = "KEY_Shift_right";
			this.KEY_Shift_right.Size = new Size(97, 23);
			this.KEY_Shift_right.TabIndex = 73;
			this.KEY_Shift_right.Text = "Right Shift+";
			this.KEY_Shift_right.UseVisualStyleBackColor = true;
			this.KEY_Shift_right.Click += this.KEY_Shift_right_Click;
			this.KEY_Ctrl_Right.Location = new Point(3, 32);
			this.KEY_Ctrl_Right.Name = "KEY_Ctrl_Right";
			this.KEY_Ctrl_Right.Size = new Size(94, 23);
			this.KEY_Ctrl_Right.TabIndex = 74;
			this.KEY_Ctrl_Right.Text = "Right  Ctrl+";
			this.KEY_Ctrl_Right.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_Right.Click += this.KEY_Ctrl_Right_Click;
			this.KEY_Win_left.Location = new Point(309, 3);
			this.KEY_Win_left.Name = "KEY_Win_left";
			this.KEY_Win_left.Size = new Size(88, 23);
			this.KEY_Win_left.TabIndex = 75;
			this.KEY_Win_left.Text = "Win+";
			this.KEY_Win_left.UseVisualStyleBackColor = true;
			this.KEY_Win_left.Click += this.KEY_Win_left_Click;
			this.KEY_Win_Right.Location = new Point(309, 32);
			this.KEY_Win_Right.Name = "KEY_Win_Right";
			this.KEY_Win_Right.Size = new Size(88, 23);
			this.KEY_Win_Right.TabIndex = 76;
			this.KEY_Win_Right.Text = "Right Win+";
			this.KEY_Win_Right.UseVisualStyleBackColor = true;
			this.KEY_Win_Right.Click += this.KEY_Win_Right_Click;
			this.KEY_ctrl_alt.Location = new Point(3, 61);
			this.KEY_ctrl_alt.Name = "KEY_ctrl_alt";
			this.KEY_ctrl_alt.Size = new Size(94, 23);
			this.KEY_ctrl_alt.TabIndex = 77;
			this.KEY_ctrl_alt.Text = "Ctrl+Alt+";
			this.KEY_ctrl_alt.UseVisualStyleBackColor = true;
			this.KEY_ctrl_alt.Click += this.KEY_ctrl_alt_Click;
			this.KEY_Ctrl_Shift.Location = new Point(106, 61);
			this.KEY_Ctrl_Shift.Name = "KEY_Ctrl_Shift";
			this.KEY_Ctrl_Shift.Size = new Size(94, 23);
			this.KEY_Ctrl_Shift.TabIndex = 78;
			this.KEY_Ctrl_Shift.Text = "Ctrl+Shift+";
			this.KEY_Ctrl_Shift.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_Shift.Click += this.KEY_Ctrl_Shift_Click;
			this.KEY_Alt_Shift.Location = new Point(206, 61);
			this.KEY_Alt_Shift.Name = "KEY_Alt_Shift";
			this.KEY_Alt_Shift.Size = new Size(97, 23);
			this.KEY_Alt_Shift.TabIndex = 79;
			this.KEY_Alt_Shift.Text = "Alt+Shift+";
			this.KEY_Alt_Shift.UseVisualStyleBackColor = true;
			this.KEY_Alt_Shift.Click += this.KEY_Alt_Shift_Click;
			this.KEY_Ctrl_Shift_Alt.Location = new Point(3, 90);
			this.KEY_Ctrl_Shift_Alt.Name = "KEY_Ctrl_Shift_Alt";
			this.KEY_Ctrl_Shift_Alt.Size = new Size(197, 23);
			this.KEY_Ctrl_Shift_Alt.TabIndex = 80;
			this.KEY_Ctrl_Shift_Alt.Text = "Ctrl+Shift+Alt+";
			this.KEY_Ctrl_Shift_Alt.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_Shift_Alt.Click += this.KEY_Ctrl_Shift_Alt_Click;
			this.KEY_Ctrl_Alt_Win.Location = new Point(206, 90);
			this.KEY_Ctrl_Alt_Win.Name = "KEY_Ctrl_Alt_Win";
			this.KEY_Ctrl_Alt_Win.Size = new Size(191, 23);
			this.KEY_Ctrl_Alt_Win.TabIndex = 81;
			this.KEY_Ctrl_Alt_Win.Text = "Ctrl+Alt+Win+";
			this.KEY_Ctrl_Alt_Win.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_Alt_Win.Click += this.KEY_Ctrl_Alt_Win_Click;
			this.KEY_Shift_Win.Location = new Point(309, 61);
			this.KEY_Shift_Win.Name = "KEY_Shift_Win";
			this.KEY_Shift_Win.Size = new Size(88, 23);
			this.KEY_Shift_Win.TabIndex = 82;
			this.KEY_Shift_Win.Text = "Shift+Win+";
			this.KEY_Shift_Win.UseVisualStyleBackColor = true;
			this.KEY_Shift_Win.Click += this.KEY_Shift_Win_Click;
			this.KEY_Ctrl_Alt_Shift_Win.Location = new Point(3, 119);
			this.KEY_Ctrl_Alt_Shift_Win.Name = "KEY_Ctrl_Alt_Shift_Win";
			this.KEY_Ctrl_Alt_Shift_Win.Size = new Size(394, 23);
			this.KEY_Ctrl_Alt_Shift_Win.TabIndex = 83;
			this.KEY_Ctrl_Alt_Shift_Win.Text = "Ctrl+Alt+Shift+Win+";
			this.KEY_Ctrl_Alt_Shift_Win.UseVisualStyleBackColor = true;
			this.KEY_Ctrl_Alt_Shift_Win.Click += this.KEY_Ctrl_Alt_Shift_Win_Click;
			this.KEY_Shift_And_1.Location = new Point(423, 3);
			this.KEY_Shift_And_1.Name = "KEY_Shift_And_1";
			this.KEY_Shift_And_1.Size = new Size(41, 23);
			this.KEY_Shift_And_1.TabIndex = 84;
			this.KEY_Shift_And_1.Text = "～";
			this.KEY_Shift_And_1.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_1.Click += this.KEY_Shift_And_1_Click;
			this.KEY_Shift_And_2.Location = new Point(470, 3);
			this.KEY_Shift_And_2.Name = "KEY_Shift_And_2";
			this.KEY_Shift_And_2.Size = new Size(41, 23);
			this.KEY_Shift_And_2.TabIndex = 85;
			this.KEY_Shift_And_2.Text = "！";
			this.KEY_Shift_And_2.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_2.Click += this.KEY_Shift_And_2_Click;
			this.KEY_Shift_And_3.Location = new Point(517, 3);
			this.KEY_Shift_And_3.Name = "KEY_Shift_And_3";
			this.KEY_Shift_And_3.Size = new Size(41, 23);
			this.KEY_Shift_And_3.TabIndex = 86;
			this.KEY_Shift_And_3.Text = "@";
			this.KEY_Shift_And_3.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_3.Click += this.KEY_Shift_And_3_Click;
			this.KEY_Shift_And_4.Location = new Point(564, 3);
			this.KEY_Shift_And_4.Name = "KEY_Shift_And_4";
			this.KEY_Shift_And_4.Size = new Size(41, 23);
			this.KEY_Shift_And_4.TabIndex = 87;
			this.KEY_Shift_And_4.Text = "#";
			this.KEY_Shift_And_4.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_4.Click += this.KEY_Shift_And_4_Click;
			this.KEY_Shift_And_5.Location = new Point(611, 3);
			this.KEY_Shift_And_5.Name = "KEY_Shift_And_5";
			this.KEY_Shift_And_5.Size = new Size(41, 23);
			this.KEY_Shift_And_5.TabIndex = 88;
			this.KEY_Shift_And_5.Text = "$";
			this.KEY_Shift_And_5.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_5.Click += this.KEY_Shift_And_5_Click;
			this.KEY_Shift_And_6.Location = new Point(423, 32);
			this.KEY_Shift_And_6.Name = "KEY_Shift_And_6";
			this.KEY_Shift_And_6.Size = new Size(41, 23);
			this.KEY_Shift_And_6.TabIndex = 89;
			this.KEY_Shift_And_6.Text = "%";
			this.KEY_Shift_And_6.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_6.Click += this.KEY_Shift_And_6_Click;
			this.KEY_Shift_And_7.Location = new Point(470, 32);
			this.KEY_Shift_And_7.Name = "KEY_Shift_And_7";
			this.KEY_Shift_And_7.Size = new Size(41, 23);
			this.KEY_Shift_And_7.TabIndex = 90;
			this.KEY_Shift_And_7.Text = "∧";
			this.KEY_Shift_And_7.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_7.Click += this.KEY_Shift_And_7_Click;
			this.KEY_Shift_And_8.Location = new Point(517, 32);
			this.KEY_Shift_And_8.Name = "KEY_Shift_And_8";
			this.KEY_Shift_And_8.Size = new Size(41, 23);
			this.KEY_Shift_And_8.TabIndex = 91;
			this.KEY_Shift_And_8.Text = "＆";
			this.KEY_Shift_And_8.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_8.Click += this.KEY_Shift_And_8_Click;
			this.KEY_Shift_And_9.Location = new Point(564, 32);
			this.KEY_Shift_And_9.Name = "KEY_Shift_And_9";
			this.KEY_Shift_And_9.Size = new Size(41, 23);
			this.KEY_Shift_And_9.TabIndex = 92;
			this.KEY_Shift_And_9.Text = "*";
			this.KEY_Shift_And_9.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_9.Click += this.KEY_Shift_And_9_Click;
			this.KEY_Shift_And_10.Location = new Point(611, 32);
			this.KEY_Shift_And_10.Name = "KEY_Shift_And_10";
			this.KEY_Shift_And_10.Size = new Size(41, 23);
			this.KEY_Shift_And_10.TabIndex = 93;
			this.KEY_Shift_And_10.Text = "(";
			this.KEY_Shift_And_10.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_10.Click += this.KEY_Shift_And_10_Click;
			this.KEY_Shift_And_11.Location = new Point(423, 61);
			this.KEY_Shift_And_11.Name = "KEY_Shift_And_11";
			this.KEY_Shift_And_11.Size = new Size(41, 23);
			this.KEY_Shift_And_11.TabIndex = 94;
			this.KEY_Shift_And_11.Text = ")";
			this.KEY_Shift_And_11.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_11.Click += this.KEY_Shift_And_11_Click;
			this.KEY_Shift_And_12.Location = new Point(470, 61);
			this.KEY_Shift_And_12.Name = "KEY_Shift_And_12";
			this.KEY_Shift_And_12.Size = new Size(41, 23);
			this.KEY_Shift_And_12.TabIndex = 95;
			this.KEY_Shift_And_12.Text = "\uffe3";
			this.KEY_Shift_And_12.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_12.Click += this.KEY_Shift_And_12_Click;
			this.KEY_Shift_And_13.Location = new Point(517, 61);
			this.KEY_Shift_And_13.Name = "KEY_Shift_And_13";
			this.KEY_Shift_And_13.Size = new Size(41, 23);
			this.KEY_Shift_And_13.TabIndex = 96;
			this.KEY_Shift_And_13.Text = "＋";
			this.KEY_Shift_And_13.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_13.Click += this.KEY_Shift_And_13_Click;
			this.KEY_Shift_And_14.Location = new Point(564, 61);
			this.KEY_Shift_And_14.Name = "KEY_Shift_And_14";
			this.KEY_Shift_And_14.Size = new Size(41, 23);
			this.KEY_Shift_And_14.TabIndex = 97;
			this.KEY_Shift_And_14.Text = "{";
			this.KEY_Shift_And_14.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_14.Click += this.KEY_Shift_And_14_Click;
			this.KEY_Shift_And_15.Location = new Point(611, 61);
			this.KEY_Shift_And_15.Name = "KEY_Shift_And_15";
			this.KEY_Shift_And_15.Size = new Size(41, 23);
			this.KEY_Shift_And_15.TabIndex = 98;
			this.KEY_Shift_And_15.Text = "}";
			this.KEY_Shift_And_15.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_15.Click += this.KEY_Shift_And_15_Click;
			this.KEY_Shift_And_16.Location = new Point(423, 90);
			this.KEY_Shift_And_16.Name = "KEY_Shift_And_16";
			this.KEY_Shift_And_16.Size = new Size(41, 23);
			this.KEY_Shift_And_16.TabIndex = 99;
			this.KEY_Shift_And_16.Text = "|";
			this.KEY_Shift_And_16.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_16.Click += this.KEY_Shift_And_16_Click;
			this.KEY_Shift_And_17.Location = new Point(470, 90);
			this.KEY_Shift_And_17.Name = "KEY_Shift_And_17";
			this.KEY_Shift_And_17.Size = new Size(41, 23);
			this.KEY_Shift_And_17.TabIndex = 100;
			this.KEY_Shift_And_17.Text = "：";
			this.KEY_Shift_And_17.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_17.Click += this.KEY_Shift_And_17_Click;
			this.KEY_Shift_And_18.Location = new Point(517, 90);
			this.KEY_Shift_And_18.Name = "KEY_Shift_And_18";
			this.KEY_Shift_And_18.Size = new Size(41, 23);
			this.KEY_Shift_And_18.TabIndex = 101;
			this.KEY_Shift_And_18.Text = "＂";
			this.KEY_Shift_And_18.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_18.Click += this.KEY_Shift_And_18_Click;
			this.KEY_Shift_And_19.Location = new Point(564, 90);
			this.KEY_Shift_And_19.Name = "KEY_Shift_And_19";
			this.KEY_Shift_And_19.Size = new Size(41, 23);
			this.KEY_Shift_And_19.TabIndex = 102;
			this.KEY_Shift_And_19.Text = "＜";
			this.KEY_Shift_And_19.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_19.Click += this.KEY_Shift_And_19_Click;
			this.KEY_Shift_And_20.Location = new Point(611, 90);
			this.KEY_Shift_And_20.Name = "KEY_Shift_And_20";
			this.KEY_Shift_And_20.Size = new Size(41, 23);
			this.KEY_Shift_And_20.TabIndex = 103;
			this.KEY_Shift_And_20.Text = "＞";
			this.KEY_Shift_And_20.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_20.Click += this.KEY_Shift_And_20_Click;
			this.KEY_Shift_And_21.Location = new Point(423, 119);
			this.KEY_Shift_And_21.Name = "KEY_Shift_And_21";
			this.KEY_Shift_And_21.Size = new Size(41, 23);
			this.KEY_Shift_And_21.TabIndex = 104;
			this.KEY_Shift_And_21.Text = "？";
			this.KEY_Shift_And_21.UseVisualStyleBackColor = true;
			this.KEY_Shift_And_21.Click += this.KEY_Shift_And_21_Click;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.KEY_Shift_And_21);
			base.Controls.Add(this.KEY_Shift_And_20);
			base.Controls.Add(this.KEY_Shift_And_19);
			base.Controls.Add(this.KEY_Shift_And_18);
			base.Controls.Add(this.KEY_Shift_And_17);
			base.Controls.Add(this.KEY_Shift_And_16);
			base.Controls.Add(this.KEY_Shift_And_15);
			base.Controls.Add(this.KEY_Shift_And_14);
			base.Controls.Add(this.KEY_Shift_And_13);
			base.Controls.Add(this.KEY_Shift_And_12);
			base.Controls.Add(this.KEY_Shift_And_11);
			base.Controls.Add(this.KEY_Shift_And_10);
			base.Controls.Add(this.KEY_Shift_And_9);
			base.Controls.Add(this.KEY_Shift_And_8);
			base.Controls.Add(this.KEY_Shift_And_7);
			base.Controls.Add(this.KEY_Shift_And_6);
			base.Controls.Add(this.KEY_Shift_And_5);
			base.Controls.Add(this.KEY_Shift_And_4);
			base.Controls.Add(this.KEY_Shift_And_3);
			base.Controls.Add(this.KEY_Shift_And_2);
			base.Controls.Add(this.KEY_Shift_And_1);
			base.Controls.Add(this.KEY_Ctrl_Alt_Shift_Win);
			base.Controls.Add(this.KEY_Shift_Win);
			base.Controls.Add(this.KEY_Ctrl_Alt_Win);
			base.Controls.Add(this.KEY_Ctrl_Shift_Alt);
			base.Controls.Add(this.KEY_Alt_Shift);
			base.Controls.Add(this.KEY_Ctrl_Shift);
			base.Controls.Add(this.KEY_ctrl_alt);
			base.Controls.Add(this.KEY_Win_Right);
			base.Controls.Add(this.KEY_Win_left);
			base.Controls.Add(this.KEY_Ctrl_Right);
			base.Controls.Add(this.KEY_Shift_right);
			base.Controls.Add(this.KEY_ALT_Right);
			base.Controls.Add(this.KEY_ALT_Left);
			base.Controls.Add(this.KEY_Shift_left);
			base.Controls.Add(this.KEY_Ctrl_left);
			base.Name = "FunKey";
			base.Size = new Size(858, 443);
			base.ResumeLayout(false);
		}

		// Token: 0x04000100 RID: 256
		private IContainer components;

		// Token: 0x04000101 RID: 257
		private Button KEY_Ctrl_left;

		// Token: 0x04000102 RID: 258
		private Button KEY_Shift_left;

		// Token: 0x04000103 RID: 259
		private Button KEY_ALT_Left;

		// Token: 0x04000104 RID: 260
		private Button KEY_ALT_Right;

		// Token: 0x04000105 RID: 261
		private Button KEY_Shift_right;

		// Token: 0x04000106 RID: 262
		private Button KEY_Ctrl_Right;

		// Token: 0x04000107 RID: 263
		private Button KEY_Win_left;

		// Token: 0x04000108 RID: 264
		private Button KEY_Win_Right;

		// Token: 0x04000109 RID: 265
		private Button KEY_ctrl_alt;

		// Token: 0x0400010A RID: 266
		private Button KEY_Ctrl_Shift;

		// Token: 0x0400010B RID: 267
		private Button KEY_Alt_Shift;

		// Token: 0x0400010C RID: 268
		private Button KEY_Ctrl_Shift_Alt;

		// Token: 0x0400010D RID: 269
		private Button KEY_Ctrl_Alt_Win;

		// Token: 0x0400010E RID: 270
		private Button KEY_Shift_Win;

		// Token: 0x0400010F RID: 271
		private Button KEY_Ctrl_Alt_Shift_Win;

		// Token: 0x04000110 RID: 272
		private Button KEY_Shift_And_1;

		// Token: 0x04000111 RID: 273
		private Button KEY_Shift_And_2;

		// Token: 0x04000112 RID: 274
		private Button KEY_Shift_And_3;

		// Token: 0x04000113 RID: 275
		private Button KEY_Shift_And_4;

		// Token: 0x04000114 RID: 276
		private Button KEY_Shift_And_5;

		// Token: 0x04000115 RID: 277
		private Button KEY_Shift_And_6;

		// Token: 0x04000116 RID: 278
		private Button KEY_Shift_And_7;

		// Token: 0x04000117 RID: 279
		private Button KEY_Shift_And_8;

		// Token: 0x04000118 RID: 280
		private Button KEY_Shift_And_9;

		// Token: 0x04000119 RID: 281
		private Button KEY_Shift_And_10;

		// Token: 0x0400011A RID: 282
		private Button KEY_Shift_And_11;

		// Token: 0x0400011B RID: 283
		private Button KEY_Shift_And_12;

		// Token: 0x0400011C RID: 284
		private Button KEY_Shift_And_13;

		// Token: 0x0400011D RID: 285
		private Button KEY_Shift_And_14;

		// Token: 0x0400011E RID: 286
		private Button KEY_Shift_And_15;

		// Token: 0x0400011F RID: 287
		private Button KEY_Shift_And_16;

		// Token: 0x04000120 RID: 288
		private Button KEY_Shift_And_17;

		// Token: 0x04000121 RID: 289
		private Button KEY_Shift_And_18;

		// Token: 0x04000122 RID: 290
		private Button KEY_Shift_And_19;

		// Token: 0x04000123 RID: 291
		private Button KEY_Shift_And_20;

		// Token: 0x04000124 RID: 292
		private Button KEY_Shift_And_21;
	}
}
