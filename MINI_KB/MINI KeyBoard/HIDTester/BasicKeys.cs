using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000016 RID: 22
	public class BasicKeys : UserControl
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00006201 File Offset: 0x00004401
		public BasicKeys()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000620F File Offset: 0x0000440F
		private void General_Char_Set()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 1;
			FormMain.KeyParam.KEY_Char_Num += 2;
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyGroupCharNum = FormMain.KeyParam.KeyGroupCharNum;
			data_Send_Buff2[(int)keyGroupCharNum] = data_Send_Buff2[(int)keyGroupCharNum] + 1;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00006248 File Offset: 0x00004448
		private void KEY_A_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 4;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "A";
			this.General_Char_Set();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000626E File Offset: 0x0000446E
		private void KEY_B_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 5;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "B";
			this.General_Char_Set();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00006294 File Offset: 0x00004494
		private void KEY_C_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 6;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "C";
			this.General_Char_Set();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000062BA File Offset: 0x000044BA
		private void KEY_D_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 7;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "D";
			this.General_Char_Set();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000062E0 File Offset: 0x000044E0
		private void KEY_E_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 8;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "E";
			this.General_Char_Set();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00006306 File Offset: 0x00004506
		private void KEY_F_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 9;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F";
			this.General_Char_Set();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000632D File Offset: 0x0000452D
		private void KEY_G_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 10;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "G";
			this.General_Char_Set();
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00006354 File Offset: 0x00004554
		private void KEY_H_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 11;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "H";
			this.General_Char_Set();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000637B File Offset: 0x0000457B
		private void KEY_I_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 12;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "I";
			this.General_Char_Set();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000063A2 File Offset: 0x000045A2
		private void KEY_J_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 13;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "J";
			this.General_Char_Set();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000063C9 File Offset: 0x000045C9
		private void KEY_K_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 14;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "K";
			this.General_Char_Set();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000063F0 File Offset: 0x000045F0
		private void KEY_L_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 15;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "L";
			this.General_Char_Set();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00006417 File Offset: 0x00004617
		private void KEY_M_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 16;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "M";
			this.General_Char_Set();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000643E File Offset: 0x0000463E
		private void KEY_N_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 17;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "N";
			this.General_Char_Set();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006465 File Offset: 0x00004665
		private void KEY_O_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 18;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "O";
			this.General_Char_Set();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000648C File Offset: 0x0000468C
		private void KEY_P_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 19;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "P";
			this.General_Char_Set();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000064B3 File Offset: 0x000046B3
		private void KEY_Q_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 20;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Q";
			this.General_Char_Set();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000064DA File Offset: 0x000046DA
		private void KEY_R_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 21;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "R";
			this.General_Char_Set();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006501 File Offset: 0x00004701
		private void KEY_S_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 22;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "S";
			this.General_Char_Set();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006528 File Offset: 0x00004728
		private void KEY_T_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 23;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "T";
			this.General_Char_Set();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000654F File Offset: 0x0000474F
		private void KEY_U_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 24;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "U";
			this.General_Char_Set();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00006576 File Offset: 0x00004776
		private void KEY_V_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 25;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "V";
			this.General_Char_Set();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000659D File Offset: 0x0000479D
		private void KEY_W_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 26;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "W";
			this.General_Char_Set();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000065C4 File Offset: 0x000047C4
		private void KEY_X_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 27;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "X";
			this.General_Char_Set();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000065EB File Offset: 0x000047EB
		private void KEY_Y_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 28;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Y";
			this.General_Char_Set();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00006612 File Offset: 0x00004812
		private void KEY_Z_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 29;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Z";
			this.General_Char_Set();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00006639 File Offset: 0x00004839
		private void KEY_1_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 30;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "!1";
			this.General_Char_Set();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00006660 File Offset: 0x00004860
		private void KEY_2_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 31;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "@2";
			this.General_Char_Set();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006687 File Offset: 0x00004887
		private void KEY_3_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 32;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "#3";
			this.General_Char_Set();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000066AE File Offset: 0x000048AE
		private void KEY_4_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 33;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "$4";
			this.General_Char_Set();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000066D5 File Offset: 0x000048D5
		private void KEY_5_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 34;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "%5";
			this.General_Char_Set();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000066FC File Offset: 0x000048FC
		private void KEY_6_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 35;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "^6";
			this.General_Char_Set();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00006723 File Offset: 0x00004923
		private void KEY_7_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 36;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "&7";
			this.General_Char_Set();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000674A File Offset: 0x0000494A
		private void KEY_8_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 37;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "*8";
			this.General_Char_Set();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006771 File Offset: 0x00004971
		private void KEY_9_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 38;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "(9";
			this.General_Char_Set();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00006798 File Offset: 0x00004998
		private void KEY_0_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 39;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = ")0";
			this.General_Char_Set();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000067BF File Offset: 0x000049BF
		private void KEY_Enter_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 40;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Enter";
			this.General_Char_Set();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000067E6 File Offset: 0x000049E6
		private void KEY_ESC_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 41;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "ESC";
			this.General_Char_Set();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000680D File Offset: 0x00004A0D
		private void KEY_BACKSPACE_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 42;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "BackSpace";
			this.General_Char_Set();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00006834 File Offset: 0x00004A34
		private void KEY_Tabel_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 43;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Tab";
			this.General_Char_Set();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000685B File Offset: 0x00004A5B
		private void KEY_SpaceKey_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 44;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Space";
			this.General_Char_Set();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006882 File Offset: 0x00004A82
		private void KEY_SubSub_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 45;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "\uffe3－";
			this.General_Char_Set();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000068A9 File Offset: 0x00004AA9
		private void KEY_ADDADD_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 46;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "+=";
			this.General_Char_Set();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000068D0 File Offset: 0x00004AD0
		private void KEY_kuohao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 47;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "{[";
			this.General_Char_Set();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000068F7 File Offset: 0x00004AF7
		private void KEY_kuohao2_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 48;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "}]";
			this.General_Char_Set();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000691E File Offset: 0x00004B1E
		private void KEY_shu_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 49;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "|\\";
			this.General_Char_Set();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006945 File Offset: 0x00004B45
		private void KEY_bolanghao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 53;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "~、";
			this.General_Char_Set();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000696C File Offset: 0x00004B6C
		private void KEY_fenhao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 51;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = ":;";
			this.General_Char_Set();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006993 File Offset: 0x00004B93
		private void KEY_yinghao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 52;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "\"'";
			this.General_Char_Set();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000069BA File Offset: 0x00004BBA
		private void KEY_douhao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 54;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "<,";
			this.General_Char_Set();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000069E1 File Offset: 0x00004BE1
		private void KEY_juhao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 55;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = ">.";
			this.General_Char_Set();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00006A08 File Offset: 0x00004C08
		private void KEY_wenhao_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 56;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "?/";
			this.General_Char_Set();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00006A2F File Offset: 0x00004C2F
		private void KEY_CapsLock_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 57;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "CapsLock";
			this.General_Char_Set();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00006A56 File Offset: 0x00004C56
		private void KEY_F1_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 58;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F1";
			this.General_Char_Set();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00006A7D File Offset: 0x00004C7D
		private void KEY_F2_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 59;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F2";
			this.General_Char_Set();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006AA4 File Offset: 0x00004CA4
		private void KEY_F3_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 60;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F3";
			this.General_Char_Set();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00006ACB File Offset: 0x00004CCB
		private void KEY_F4_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 61;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F4";
			this.General_Char_Set();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00006AF2 File Offset: 0x00004CF2
		private void KEY_F5_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 62;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F5";
			this.General_Char_Set();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006B19 File Offset: 0x00004D19
		private void KEY_F6_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 63;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F6";
			this.General_Char_Set();
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006B40 File Offset: 0x00004D40
		private void KEY_F7_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 64;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F7";
			this.General_Char_Set();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006B67 File Offset: 0x00004D67
		private void KEY_F8_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 65;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F8";
			this.General_Char_Set();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006B8E File Offset: 0x00004D8E
		private void KEY_F9_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 66;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F9";
			this.General_Char_Set();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006BB5 File Offset: 0x00004DB5
		private void KEY_F10_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 67;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F10";
			this.General_Char_Set();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00006BDC File Offset: 0x00004DDC
		private void KEY_F11_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 68;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F11";
			this.General_Char_Set();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006C03 File Offset: 0x00004E03
		private void KEY_F12_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 69;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "F12";
			this.General_Char_Set();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006C2A File Offset: 0x00004E2A
		private void KEY_PrtSc_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 70;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "PrtSc";
			this.General_Char_Set();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006C51 File Offset: 0x00004E51
		private void KEY_ScrollLock_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 71;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "ScLock";
			this.General_Char_Set();
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006C78 File Offset: 0x00004E78
		private void KEY_PauseBreak_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 72;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "PaBk";
			this.General_Char_Set();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006C9F File Offset: 0x00004E9F
		private void KEY_INS_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 73;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Ins";
			this.General_Char_Set();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00006CC6 File Offset: 0x00004EC6
		private void KEY_HOME_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 74;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Home";
			this.General_Char_Set();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00006CED File Offset: 0x00004EED
		private void KEY_PgUg_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 75;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "PageUp";
			this.General_Char_Set();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006D14 File Offset: 0x00004F14
		private void KEY_DEL_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 76;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "Delete";
			this.General_Char_Set();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006D3B File Offset: 0x00004F3B
		private void KEY_End_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 77;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "End";
			this.General_Char_Set();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006D62 File Offset: 0x00004F62
		private void KEY_PgDn_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 78;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "PageDown";
			this.General_Char_Set();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006D89 File Offset: 0x00004F89
		private void KEY_jiantou_right_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 79;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "→";
			this.General_Char_Set();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006DB0 File Offset: 0x00004FB0
		private void KEY_jiantou_left_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 80;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "←";
			this.General_Char_Set();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006DD7 File Offset: 0x00004FD7
		private void KEY_jiantou_Down_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 81;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "↓";
			this.General_Char_Set();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006DFE File Offset: 0x00004FFE
		private void KEY_jiantou_Up_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 82;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "↑";
			this.General_Char_Set();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006E25 File Offset: 0x00005025
		private void KEY_NUM_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 83;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "NumLock";
			this.General_Char_Set();
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006E4C File Offset: 0x0000504C
		private void KEY_DIV_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 84;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "÷";
			this.General_Char_Set();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00006E73 File Offset: 0x00005073
		private void KEY_multiply_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 85;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "×";
			this.General_Char_Set();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006E9A File Offset: 0x0000509A
		private void KEY_sub_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 86;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "－";
			this.General_Char_Set();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006EC1 File Offset: 0x000050C1
		private void KEY_add_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 87;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "＋";
			this.General_Char_Set();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006EE8 File Offset: 0x000050E8
		private void KEY_MIN_1_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 89;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "1";
			this.General_Char_Set();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006F0F File Offset: 0x0000510F
		private void KEY_MIN_2_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 90;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "2";
			this.General_Char_Set();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006F36 File Offset: 0x00005136
		private void KEY_MIN_3_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 91;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "3";
			this.General_Char_Set();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006F5D File Offset: 0x0000515D
		private void KEY_MIN_4_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 92;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "4";
			this.General_Char_Set();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006F84 File Offset: 0x00005184
		private void KEY_MIN_5_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 93;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "5";
			this.General_Char_Set();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006FAB File Offset: 0x000051AB
		private void KEY_MIN_6_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 94;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "6";
			this.General_Char_Set();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006FD2 File Offset: 0x000051D2
		private void KEY_MIN_7_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 95;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "7";
			this.General_Char_Set();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006FF9 File Offset: 0x000051F9
		private void KEY_MIN_8_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 96;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "8";
			this.General_Char_Set();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007020 File Offset: 0x00005220
		private void KEY_MIN_9_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 97;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "9";
			this.General_Char_Set();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007047 File Offset: 0x00005247
		private void KEY_MIN_0_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 98;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "0";
			this.General_Char_Set();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000706E File Offset: 0x0000526E
		private void KEY_MIN_Dot_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 99;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "▪";
			this.General_Char_Set();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007095 File Offset: 0x00005295
		private void KEY_Menu_Click(object sender, EventArgs e)
		{
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 101;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = "▤";
			this.General_Char_Set();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000070BC File Offset: 0x000052BC
		private void Key_Ctrl_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 1;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Ctrl";
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff2[(int)keyType_Num] = data_Send_Buff2[(int)keyType_Num] | 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007114 File Offset: 0x00005314
		private void Key_Shift_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 2;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Shift";
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff2[(int)keyType_Num] = data_Send_Buff2[(int)keyType_Num] | 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000716C File Offset: 0x0000536C
		private void Key_Alt_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 4;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Alt";
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff2[(int)keyType_Num] = data_Send_Buff2[(int)keyType_Num] | 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000071C4 File Offset: 0x000053C4
		private void Key_Win_Click(object sender, EventArgs e)
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte b = FormMain.KeyParam.KEY_Char_Num - 1;
			data_Send_Buff[(int)b] = data_Send_Buff[(int)b] | 8;
			FormMain.KeyParam.FunKeyChar[(int)FormMain.KeyParam.FunKEY_Char_Num] = "Win";
			byte[] data_Send_Buff2 = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff2[(int)keyType_Num] = data_Send_Buff2[(int)keyType_Num] | 1;
			FormMain.KeyParam.FunKEY_Char_Num += 1;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000721A File Offset: 0x0000541A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000723C File Offset: 0x0000543C
		private void InitializeComponent()
		{
			this.KEY_A = new Button();
			this.KEY_B = new Button();
			this.KEY_C = new Button();
			this.KEY_D = new Button();
			this.KEY_E = new Button();
			this.KEY_F = new Button();
			this.KEY_G = new Button();
			this.KEY_H = new Button();
			this.KEY_I = new Button();
			this.KEY_J = new Button();
			this.KEY_K = new Button();
			this.KEY_W = new Button();
			this.KEY_V = new Button();
			this.KEY_U = new Button();
			this.KEY_T = new Button();
			this.KEY_S = new Button();
			this.KEY_R = new Button();
			this.KEY_Q = new Button();
			this.KEY_P = new Button();
			this.KEY_O = new Button();
			this.KEY_N = new Button();
			this.KEY_M = new Button();
			this.KEY_L = new Button();
			this.KEY_8 = new Button();
			this.KEY_7 = new Button();
			this.KEY_6 = new Button();
			this.KEY_5 = new Button();
			this.KEY_4 = new Button();
			this.KEY_3 = new Button();
			this.KEY_2 = new Button();
			this.KEY_1 = new Button();
			this.KEY_9 = new Button();
			this.KEY_Z = new Button();
			this.KEY_Y = new Button();
			this.KEY_X = new Button();
			this.KEY_0 = new Button();
			this.KEY_F12 = new Button();
			this.KEY_F11 = new Button();
			this.KEY_F10 = new Button();
			this.KEY_F9 = new Button();
			this.KEY_F8 = new Button();
			this.KEY_F7 = new Button();
			this.KEY_F6 = new Button();
			this.KEY_F5 = new Button();
			this.KEY_F4 = new Button();
			this.KEY_F3 = new Button();
			this.KEY_F2 = new Button();
			this.KEY_F1 = new Button();
			this.KEY_ESC = new Button();
			this.KEY_PrtSc = new Button();
			this.KEY_PauseBreak = new Button();
			this.KEY_INS = new Button();
			this.KEY_DEL = new Button();
			this.KEY_HOME = new Button();
			this.KEY_PgUg = new Button();
			this.KEY_PgDn = new Button();
			this.KEY_End = new Button();
			this.KEY_SubSub = new Button();
			this.KEY_ADDADD = new Button();
			this.KEY_BACKSPACE = new Button();
			this.KEY_Tabel = new Button();
			this.KEY_kuohao = new Button();
			this.KEY_kuohao2 = new Button();
			this.KEY_shu = new Button();
			this.KEY_fenhao = new Button();
			this.KEY_yinghao = new Button();
			this.KEY_Enter = new Button();
			this.KEY_bolanghao = new Button();
			this.KEY_douhao = new Button();
			this.KEY_juhao = new Button();
			this.KEY_wenhao = new Button();
			this.KEY_jiantou_left = new Button();
			this.KEY_jiantou_Up = new Button();
			this.KEY_jiantou_Down = new Button();
			this.KEY_jiantou_right = new Button();
			this.KEY_add = new Button();
			this.KEY_sub = new Button();
			this.KEY_multiply = new Button();
			this.KEY_DIV = new Button();
			this.KEY_NUM = new Button();
			this.KEY_MIN_0 = new Button();
			this.KEY_MIN_9 = new Button();
			this.KEY_MIN_8 = new Button();
			this.KEY_MIN_7 = new Button();
			this.KEY_MIN_6 = new Button();
			this.KEY_MIN_5 = new Button();
			this.KEY_MIN_4 = new Button();
			this.KEY_MIN_3 = new Button();
			this.KEY_MIN_2 = new Button();
			this.KEY_MIN_1 = new Button();
			this.KEY_MIN_Dot = new Button();
			this.KEY_CapsLock = new Button();
			this.KEY_SpaceKey = new Button();
			this.KEY_ScrollLock = new Button();
			this.KEY_Menu = new Button();
			this.Key_Ctrl = new Button();
			this.Key_Shift = new Button();
			this.Key_Alt = new Button();
			this.Key_Win = new Button();
			base.SuspendLayout();
			this.KEY_A.Location = new Point(4, 94);
			this.KEY_A.Name = "KEY_A";
			this.KEY_A.Size = new Size(44, 23);
			this.KEY_A.TabIndex = 0;
			this.KEY_A.Text = "A";
			this.KEY_A.UseVisualStyleBackColor = true;
			this.KEY_A.Click += this.KEY_A_Click;
			this.KEY_B.Location = new Point(54, 94);
			this.KEY_B.Name = "KEY_B";
			this.KEY_B.Size = new Size(45, 23);
			this.KEY_B.TabIndex = 1;
			this.KEY_B.Text = "B";
			this.KEY_B.UseVisualStyleBackColor = true;
			this.KEY_B.Click += this.KEY_B_Click;
			this.KEY_C.Location = new Point(105, 94);
			this.KEY_C.Name = "KEY_C";
			this.KEY_C.Size = new Size(45, 23);
			this.KEY_C.TabIndex = 2;
			this.KEY_C.Text = "C";
			this.KEY_C.UseVisualStyleBackColor = true;
			this.KEY_C.Click += this.KEY_C_Click;
			this.KEY_D.Location = new Point(156, 94);
			this.KEY_D.Name = "KEY_D";
			this.KEY_D.Size = new Size(45, 23);
			this.KEY_D.TabIndex = 3;
			this.KEY_D.Text = "D";
			this.KEY_D.UseVisualStyleBackColor = true;
			this.KEY_D.Click += this.KEY_D_Click;
			this.KEY_E.Location = new Point(207, 94);
			this.KEY_E.Name = "KEY_E";
			this.KEY_E.Size = new Size(45, 23);
			this.KEY_E.TabIndex = 4;
			this.KEY_E.Text = "E";
			this.KEY_E.UseVisualStyleBackColor = true;
			this.KEY_E.Click += this.KEY_E_Click;
			this.KEY_F.Location = new Point(258, 94);
			this.KEY_F.Name = "KEY_F";
			this.KEY_F.Size = new Size(45, 23);
			this.KEY_F.TabIndex = 5;
			this.KEY_F.Text = "F";
			this.KEY_F.UseVisualStyleBackColor = true;
			this.KEY_F.Click += this.KEY_F_Click;
			this.KEY_G.Location = new Point(309, 94);
			this.KEY_G.Name = "KEY_G";
			this.KEY_G.Size = new Size(45, 23);
			this.KEY_G.TabIndex = 7;
			this.KEY_G.Text = "G";
			this.KEY_G.UseVisualStyleBackColor = true;
			this.KEY_G.Click += this.KEY_G_Click;
			this.KEY_H.Location = new Point(360, 94);
			this.KEY_H.Name = "KEY_H";
			this.KEY_H.Size = new Size(45, 23);
			this.KEY_H.TabIndex = 8;
			this.KEY_H.Text = "H";
			this.KEY_H.UseVisualStyleBackColor = true;
			this.KEY_H.Click += this.KEY_H_Click;
			this.KEY_I.Location = new Point(411, 94);
			this.KEY_I.Name = "KEY_I";
			this.KEY_I.Size = new Size(45, 23);
			this.KEY_I.TabIndex = 9;
			this.KEY_I.Text = "I";
			this.KEY_I.UseVisualStyleBackColor = true;
			this.KEY_I.Click += this.KEY_I_Click;
			this.KEY_J.Location = new Point(462, 94);
			this.KEY_J.Name = "KEY_J";
			this.KEY_J.Size = new Size(45, 23);
			this.KEY_J.TabIndex = 10;
			this.KEY_J.Text = "J";
			this.KEY_J.UseVisualStyleBackColor = true;
			this.KEY_J.Click += this.KEY_J_Click;
			this.KEY_K.Location = new Point(513, 94);
			this.KEY_K.Name = "KEY_K";
			this.KEY_K.Size = new Size(45, 23);
			this.KEY_K.TabIndex = 11;
			this.KEY_K.Text = "K";
			this.KEY_K.UseVisualStyleBackColor = true;
			this.KEY_K.Click += this.KEY_K_Click;
			this.KEY_W.Location = new Point(464, 123);
			this.KEY_W.Name = "KEY_W";
			this.KEY_W.Size = new Size(45, 23);
			this.KEY_W.TabIndex = 23;
			this.KEY_W.Text = "W";
			this.KEY_W.UseVisualStyleBackColor = true;
			this.KEY_W.Click += this.KEY_W_Click;
			this.KEY_V.Location = new Point(413, 123);
			this.KEY_V.Name = "KEY_V";
			this.KEY_V.Size = new Size(45, 23);
			this.KEY_V.TabIndex = 22;
			this.KEY_V.Text = "V";
			this.KEY_V.UseVisualStyleBackColor = true;
			this.KEY_V.Click += this.KEY_V_Click;
			this.KEY_U.Location = new Point(362, 123);
			this.KEY_U.Name = "KEY_U";
			this.KEY_U.Size = new Size(45, 23);
			this.KEY_U.TabIndex = 21;
			this.KEY_U.Text = "U";
			this.KEY_U.UseVisualStyleBackColor = true;
			this.KEY_U.Click += this.KEY_U_Click;
			this.KEY_T.Location = new Point(309, 123);
			this.KEY_T.Name = "KEY_T";
			this.KEY_T.Size = new Size(47, 23);
			this.KEY_T.TabIndex = 20;
			this.KEY_T.Text = "T";
			this.KEY_T.UseVisualStyleBackColor = true;
			this.KEY_T.Click += this.KEY_T_Click;
			this.KEY_S.Location = new Point(260, 123);
			this.KEY_S.Name = "KEY_S";
			this.KEY_S.Size = new Size(45, 23);
			this.KEY_S.TabIndex = 19;
			this.KEY_S.Text = "S";
			this.KEY_S.UseVisualStyleBackColor = true;
			this.KEY_S.Click += this.KEY_S_Click;
			this.KEY_R.Location = new Point(209, 123);
			this.KEY_R.Name = "KEY_R";
			this.KEY_R.Size = new Size(45, 23);
			this.KEY_R.TabIndex = 18;
			this.KEY_R.Text = "R";
			this.KEY_R.UseVisualStyleBackColor = true;
			this.KEY_R.Click += this.KEY_R_Click;
			this.KEY_Q.Location = new Point(158, 123);
			this.KEY_Q.Name = "KEY_Q";
			this.KEY_Q.Size = new Size(45, 23);
			this.KEY_Q.TabIndex = 17;
			this.KEY_Q.Text = "Q";
			this.KEY_Q.UseVisualStyleBackColor = true;
			this.KEY_Q.Click += this.KEY_Q_Click;
			this.KEY_P.Location = new Point(105, 123);
			this.KEY_P.Name = "KEY_P";
			this.KEY_P.Size = new Size(47, 23);
			this.KEY_P.TabIndex = 16;
			this.KEY_P.Text = "P";
			this.KEY_P.UseVisualStyleBackColor = true;
			this.KEY_P.Click += this.KEY_P_Click;
			this.KEY_O.Location = new Point(56, 123);
			this.KEY_O.Name = "KEY_O";
			this.KEY_O.Size = new Size(45, 23);
			this.KEY_O.TabIndex = 15;
			this.KEY_O.Text = "O";
			this.KEY_O.UseVisualStyleBackColor = true;
			this.KEY_O.Click += this.KEY_O_Click;
			this.KEY_N.Location = new Point(5, 123);
			this.KEY_N.Name = "KEY_N";
			this.KEY_N.Size = new Size(45, 23);
			this.KEY_N.TabIndex = 14;
			this.KEY_N.Text = "N";
			this.KEY_N.UseVisualStyleBackColor = true;
			this.KEY_N.Click += this.KEY_N_Click;
			this.KEY_M.Location = new Point(616, 94);
			this.KEY_M.Name = "KEY_M";
			this.KEY_M.Size = new Size(46, 23);
			this.KEY_M.TabIndex = 13;
			this.KEY_M.Text = "M";
			this.KEY_M.UseVisualStyleBackColor = true;
			this.KEY_M.Click += this.KEY_M_Click;
			this.KEY_L.Location = new Point(565, 94);
			this.KEY_L.Name = "KEY_L";
			this.KEY_L.Size = new Size(44, 23);
			this.KEY_L.TabIndex = 12;
			this.KEY_L.Text = "L";
			this.KEY_L.UseVisualStyleBackColor = true;
			this.KEY_L.Click += this.KEY_L_Click;
			this.KEY_8.Location = new Point(411, 65);
			this.KEY_8.Name = "KEY_8";
			this.KEY_8.Size = new Size(45, 23);
			this.KEY_8.TabIndex = 35;
			this.KEY_8.Text = "* 8";
			this.KEY_8.UseVisualStyleBackColor = true;
			this.KEY_8.Click += this.KEY_8_Click;
			this.KEY_7.Location = new Point(360, 65);
			this.KEY_7.Name = "KEY_7";
			this.KEY_7.Size = new Size(45, 23);
			this.KEY_7.TabIndex = 34;
			this.KEY_7.Text = "＆ 7";
			this.KEY_7.UseVisualStyleBackColor = true;
			this.KEY_7.Click += this.KEY_7_Click;
			this.KEY_6.Location = new Point(309, 65);
			this.KEY_6.Name = "KEY_6";
			this.KEY_6.Size = new Size(45, 23);
			this.KEY_6.TabIndex = 33;
			this.KEY_6.Text = "^ 6";
			this.KEY_6.UseVisualStyleBackColor = true;
			this.KEY_6.Click += this.KEY_6_Click;
			this.KEY_5.Location = new Point(258, 65);
			this.KEY_5.Name = "KEY_5";
			this.KEY_5.Size = new Size(45, 23);
			this.KEY_5.TabIndex = 32;
			this.KEY_5.Text = "% 5";
			this.KEY_5.UseVisualStyleBackColor = true;
			this.KEY_5.Click += this.KEY_5_Click;
			this.KEY_4.Location = new Point(207, 65);
			this.KEY_4.Name = "KEY_4";
			this.KEY_4.Size = new Size(45, 23);
			this.KEY_4.TabIndex = 31;
			this.KEY_4.Text = "$ 4";
			this.KEY_4.UseVisualStyleBackColor = true;
			this.KEY_4.Click += this.KEY_4_Click;
			this.KEY_3.Location = new Point(156, 65);
			this.KEY_3.Name = "KEY_3";
			this.KEY_3.Size = new Size(45, 23);
			this.KEY_3.TabIndex = 30;
			this.KEY_3.Text = "# 3";
			this.KEY_3.UseVisualStyleBackColor = true;
			this.KEY_3.Click += this.KEY_3_Click;
			this.KEY_2.Location = new Point(105, 65);
			this.KEY_2.Name = "KEY_2";
			this.KEY_2.Size = new Size(45, 23);
			this.KEY_2.TabIndex = 29;
			this.KEY_2.Text = "@ 2";
			this.KEY_2.UseVisualStyleBackColor = true;
			this.KEY_2.Click += this.KEY_2_Click;
			this.KEY_1.Location = new Point(54, 65);
			this.KEY_1.Name = "KEY_1";
			this.KEY_1.Size = new Size(45, 23);
			this.KEY_1.TabIndex = 28;
			this.KEY_1.Text = "! 1";
			this.KEY_1.UseVisualStyleBackColor = true;
			this.KEY_1.Click += this.KEY_1_Click;
			this.KEY_9.Location = new Point(462, 65);
			this.KEY_9.Name = "KEY_9";
			this.KEY_9.Size = new Size(45, 23);
			this.KEY_9.TabIndex = 27;
			this.KEY_9.Text = "( 9";
			this.KEY_9.UseVisualStyleBackColor = true;
			this.KEY_9.Click += this.KEY_9_Click;
			this.KEY_Z.Location = new Point(615, 123);
			this.KEY_Z.Name = "KEY_Z";
			this.KEY_Z.Size = new Size(47, 23);
			this.KEY_Z.TabIndex = 26;
			this.KEY_Z.Text = "Z";
			this.KEY_Z.UseVisualStyleBackColor = true;
			this.KEY_Z.Click += this.KEY_Z_Click;
			this.KEY_Y.Location = new Point(565, 123);
			this.KEY_Y.Name = "KEY_Y";
			this.KEY_Y.Size = new Size(45, 23);
			this.KEY_Y.TabIndex = 25;
			this.KEY_Y.Text = "Y";
			this.KEY_Y.UseVisualStyleBackColor = true;
			this.KEY_Y.Click += this.KEY_Y_Click;
			this.KEY_X.Location = new Point(515, 123);
			this.KEY_X.Name = "KEY_X";
			this.KEY_X.Size = new Size(44, 23);
			this.KEY_X.TabIndex = 24;
			this.KEY_X.Text = "X";
			this.KEY_X.UseVisualStyleBackColor = true;
			this.KEY_X.Click += this.KEY_X_Click;
			this.KEY_0.Location = new Point(512, 65);
			this.KEY_0.Name = "KEY_0";
			this.KEY_0.Size = new Size(45, 23);
			this.KEY_0.TabIndex = 36;
			this.KEY_0.Text = ") 0";
			this.KEY_0.UseVisualStyleBackColor = true;
			this.KEY_0.Click += this.KEY_0_Click;
			this.KEY_F12.Location = new Point(617, 7);
			this.KEY_F12.Name = "KEY_F12";
			this.KEY_F12.Size = new Size(44, 23);
			this.KEY_F12.TabIndex = 48;
			this.KEY_F12.Text = "F12";
			this.KEY_F12.UseVisualStyleBackColor = true;
			this.KEY_F12.Click += this.KEY_F12_Click;
			this.KEY_F11.Location = new Point(566, 7);
			this.KEY_F11.Name = "KEY_F11";
			this.KEY_F11.Size = new Size(45, 23);
			this.KEY_F11.TabIndex = 47;
			this.KEY_F11.Text = "F11";
			this.KEY_F11.UseVisualStyleBackColor = true;
			this.KEY_F11.Click += this.KEY_F11_Click;
			this.KEY_F10.Location = new Point(515, 7);
			this.KEY_F10.Name = "KEY_F10";
			this.KEY_F10.Size = new Size(45, 23);
			this.KEY_F10.TabIndex = 46;
			this.KEY_F10.Text = "F10";
			this.KEY_F10.UseVisualStyleBackColor = true;
			this.KEY_F10.Click += this.KEY_F10_Click;
			this.KEY_F9.Location = new Point(464, 7);
			this.KEY_F9.Name = "KEY_F9";
			this.KEY_F9.Size = new Size(45, 23);
			this.KEY_F9.TabIndex = 45;
			this.KEY_F9.Text = "F9";
			this.KEY_F9.UseVisualStyleBackColor = true;
			this.KEY_F9.Click += this.KEY_F9_Click;
			this.KEY_F8.Location = new Point(413, 7);
			this.KEY_F8.Name = "KEY_F8";
			this.KEY_F8.Size = new Size(45, 23);
			this.KEY_F8.TabIndex = 44;
			this.KEY_F8.Text = "F8";
			this.KEY_F8.UseVisualStyleBackColor = true;
			this.KEY_F8.Click += this.KEY_F8_Click;
			this.KEY_F7.Location = new Point(362, 7);
			this.KEY_F7.Name = "KEY_F7";
			this.KEY_F7.Size = new Size(45, 23);
			this.KEY_F7.TabIndex = 43;
			this.KEY_F7.Text = "F7";
			this.KEY_F7.UseVisualStyleBackColor = true;
			this.KEY_F7.Click += this.KEY_F7_Click;
			this.KEY_F6.Location = new Point(311, 7);
			this.KEY_F6.Name = "KEY_F6";
			this.KEY_F6.Size = new Size(45, 23);
			this.KEY_F6.TabIndex = 42;
			this.KEY_F6.Text = "F6";
			this.KEY_F6.UseVisualStyleBackColor = true;
			this.KEY_F6.Click += this.KEY_F6_Click;
			this.KEY_F5.Location = new Point(260, 7);
			this.KEY_F5.Name = "KEY_F5";
			this.KEY_F5.Size = new Size(45, 23);
			this.KEY_F5.TabIndex = 41;
			this.KEY_F5.Text = "F5";
			this.KEY_F5.UseVisualStyleBackColor = true;
			this.KEY_F5.Click += this.KEY_F5_Click;
			this.KEY_F4.Location = new Point(209, 7);
			this.KEY_F4.Name = "KEY_F4";
			this.KEY_F4.Size = new Size(45, 23);
			this.KEY_F4.TabIndex = 40;
			this.KEY_F4.Text = "F4";
			this.KEY_F4.UseVisualStyleBackColor = true;
			this.KEY_F4.Click += this.KEY_F4_Click;
			this.KEY_F3.Location = new Point(158, 7);
			this.KEY_F3.Name = "KEY_F3";
			this.KEY_F3.Size = new Size(45, 23);
			this.KEY_F3.TabIndex = 39;
			this.KEY_F3.Text = "F3";
			this.KEY_F3.UseVisualStyleBackColor = true;
			this.KEY_F3.Click += this.KEY_F3_Click;
			this.KEY_F2.Location = new Point(107, 7);
			this.KEY_F2.Name = "KEY_F2";
			this.KEY_F2.Size = new Size(45, 23);
			this.KEY_F2.TabIndex = 38;
			this.KEY_F2.Text = "F2";
			this.KEY_F2.UseVisualStyleBackColor = true;
			this.KEY_F2.Click += this.KEY_F2_Click;
			this.KEY_F1.Location = new Point(56, 5);
			this.KEY_F1.Name = "KEY_F1";
			this.KEY_F1.Size = new Size(45, 23);
			this.KEY_F1.TabIndex = 37;
			this.KEY_F1.Text = "F1";
			this.KEY_F1.UseVisualStyleBackColor = true;
			this.KEY_F1.Click += this.KEY_F1_Click;
			this.KEY_ESC.Location = new Point(4, 5);
			this.KEY_ESC.Name = "KEY_ESC";
			this.KEY_ESC.Size = new Size(45, 23);
			this.KEY_ESC.TabIndex = 49;
			this.KEY_ESC.Text = "ESC";
			this.KEY_ESC.UseVisualStyleBackColor = true;
			this.KEY_ESC.Click += this.KEY_ESC_Click;
			this.KEY_PrtSc.Location = new Point(4, 36);
			this.KEY_PrtSc.Name = "KEY_PrtSc";
			this.KEY_PrtSc.Size = new Size(76, 23);
			this.KEY_PrtSc.TabIndex = 50;
			this.KEY_PrtSc.Text = "PrtScSysRq";
			this.KEY_PrtSc.UseVisualStyleBackColor = true;
			this.KEY_PrtSc.Click += this.KEY_PrtSc_Click;
			this.KEY_PauseBreak.Location = new Point(173, 36);
			this.KEY_PauseBreak.Name = "KEY_PauseBreak";
			this.KEY_PauseBreak.Size = new Size(90, 23);
			this.KEY_PauseBreak.TabIndex = 51;
			this.KEY_PauseBreak.Text = "PauseBreak";
			this.KEY_PauseBreak.UseVisualStyleBackColor = true;
			this.KEY_PauseBreak.Click += this.KEY_PauseBreak_Click;
			this.KEY_INS.Location = new Point(269, 36);
			this.KEY_INS.Name = "KEY_INS";
			this.KEY_INS.Size = new Size(54, 23);
			this.KEY_INS.TabIndex = 52;
			this.KEY_INS.Text = "Insert";
			this.KEY_INS.UseVisualStyleBackColor = true;
			this.KEY_INS.Click += this.KEY_INS_Click;
			this.KEY_DEL.Location = new Point(329, 36);
			this.KEY_DEL.Name = "KEY_DEL";
			this.KEY_DEL.Size = new Size(63, 23);
			this.KEY_DEL.TabIndex = 53;
			this.KEY_DEL.Text = "Delete";
			this.KEY_DEL.UseVisualStyleBackColor = true;
			this.KEY_DEL.Click += this.KEY_DEL_Click;
			this.KEY_HOME.Location = new Point(398, 36);
			this.KEY_HOME.Name = "KEY_HOME";
			this.KEY_HOME.Size = new Size(58, 23);
			this.KEY_HOME.TabIndex = 54;
			this.KEY_HOME.Text = "Home";
			this.KEY_HOME.UseVisualStyleBackColor = true;
			this.KEY_HOME.Click += this.KEY_HOME_Click;
			this.KEY_PgUg.Location = new Point(462, 36);
			this.KEY_PgUg.Name = "KEY_PgUg";
			this.KEY_PgUg.Size = new Size(62, 23);
			this.KEY_PgUg.TabIndex = 56;
			this.KEY_PgUg.Text = "Page Up";
			this.KEY_PgUg.UseVisualStyleBackColor = true;
			this.KEY_PgUg.Click += this.KEY_PgUg_Click;
			this.KEY_PgDn.Location = new Point(532, 36);
			this.KEY_PgDn.Name = "KEY_PgDn";
			this.KEY_PgDn.Size = new Size(70, 23);
			this.KEY_PgDn.TabIndex = 57;
			this.KEY_PgDn.Text = "Page Down";
			this.KEY_PgDn.UseVisualStyleBackColor = true;
			this.KEY_PgDn.Click += this.KEY_PgDn_Click;
			this.KEY_End.Location = new Point(608, 36);
			this.KEY_End.Name = "KEY_End";
			this.KEY_End.Size = new Size(53, 23);
			this.KEY_End.TabIndex = 58;
			this.KEY_End.Text = "End";
			this.KEY_End.UseVisualStyleBackColor = true;
			this.KEY_End.Click += this.KEY_End_Click;
			this.KEY_SubSub.Location = new Point(565, 65);
			this.KEY_SubSub.Name = "KEY_SubSub";
			this.KEY_SubSub.Size = new Size(45, 23);
			this.KEY_SubSub.TabIndex = 59;
			this.KEY_SubSub.Text = "\uffe3－";
			this.KEY_SubSub.UseVisualStyleBackColor = true;
			this.KEY_SubSub.Click += this.KEY_SubSub_Click;
			this.KEY_ADDADD.Location = new Point(617, 65);
			this.KEY_ADDADD.Name = "KEY_ADDADD";
			this.KEY_ADDADD.Size = new Size(45, 23);
			this.KEY_ADDADD.TabIndex = 60;
			this.KEY_ADDADD.Text = "＋=";
			this.KEY_ADDADD.UseVisualStyleBackColor = true;
			this.KEY_ADDADD.Click += this.KEY_ADDADD_Click;
			this.KEY_BACKSPACE.Location = new Point(372, 181);
			this.KEY_BACKSPACE.Name = "KEY_BACKSPACE";
			this.KEY_BACKSPACE.Size = new Size(92, 23);
			this.KEY_BACKSPACE.TabIndex = 61;
			this.KEY_BACKSPACE.Text = "← Backspace";
			this.KEY_BACKSPACE.UseVisualStyleBackColor = true;
			this.KEY_BACKSPACE.Click += this.KEY_BACKSPACE_Click;
			this.KEY_Tabel.Location = new Point(4, 152);
			this.KEY_Tabel.Name = "KEY_Tabel";
			this.KEY_Tabel.Size = new Size(97, 23);
			this.KEY_Tabel.TabIndex = 62;
			this.KEY_Tabel.Text = "Tab";
			this.KEY_Tabel.UseVisualStyleBackColor = true;
			this.KEY_Tabel.Click += this.KEY_Tabel_Click;
			this.KEY_kuohao.Location = new Point(309, 152);
			this.KEY_kuohao.Name = "KEY_kuohao";
			this.KEY_kuohao.Size = new Size(45, 23);
			this.KEY_kuohao.TabIndex = 63;
			this.KEY_kuohao.Text = "{ [";
			this.KEY_kuohao.UseVisualStyleBackColor = true;
			this.KEY_kuohao.Click += this.KEY_kuohao_Click;
			this.KEY_kuohao2.Location = new Point(362, 152);
			this.KEY_kuohao2.Name = "KEY_kuohao2";
			this.KEY_kuohao2.Size = new Size(45, 23);
			this.KEY_kuohao2.TabIndex = 64;
			this.KEY_kuohao2.Text = "} ]";
			this.KEY_kuohao2.UseVisualStyleBackColor = true;
			this.KEY_kuohao2.Click += this.KEY_kuohao2_Click;
			this.KEY_shu.Location = new Point(413, 152);
			this.KEY_shu.Name = "KEY_shu";
			this.KEY_shu.Size = new Size(45, 23);
			this.KEY_shu.TabIndex = 65;
			this.KEY_shu.Text = "| \\";
			this.KEY_shu.UseVisualStyleBackColor = true;
			this.KEY_shu.Click += this.KEY_shu_Click;
			this.KEY_fenhao.Location = new Point(464, 152);
			this.KEY_fenhao.Name = "KEY_fenhao";
			this.KEY_fenhao.Size = new Size(45, 23);
			this.KEY_fenhao.TabIndex = 66;
			this.KEY_fenhao.Text = "： ；";
			this.KEY_fenhao.UseVisualStyleBackColor = true;
			this.KEY_fenhao.Click += this.KEY_fenhao_Click;
			this.KEY_yinghao.Location = new Point(513, 152);
			this.KEY_yinghao.Name = "KEY_yinghao";
			this.KEY_yinghao.Size = new Size(45, 23);
			this.KEY_yinghao.TabIndex = 67;
			this.KEY_yinghao.Text = "＂ ＇";
			this.KEY_yinghao.UseVisualStyleBackColor = true;
			this.KEY_yinghao.Click += this.KEY_yinghao_Click;
			this.KEY_Enter.Location = new Point(209, 152);
			this.KEY_Enter.Name = "KEY_Enter";
			this.KEY_Enter.Size = new Size(94, 23);
			this.KEY_Enter.TabIndex = 68;
			this.KEY_Enter.Text = "Enter";
			this.KEY_Enter.UseVisualStyleBackColor = true;
			this.KEY_Enter.Click += this.KEY_Enter_Click;
			this.KEY_bolanghao.Location = new Point(4, 65);
			this.KEY_bolanghao.Name = "KEY_bolanghao";
			this.KEY_bolanghao.Size = new Size(45, 23);
			this.KEY_bolanghao.TabIndex = 69;
			this.KEY_bolanghao.Text = "~ 、";
			this.KEY_bolanghao.UseVisualStyleBackColor = true;
			this.KEY_bolanghao.Click += this.KEY_bolanghao_Click;
			this.KEY_douhao.Location = new Point(564, 152);
			this.KEY_douhao.Name = "KEY_douhao";
			this.KEY_douhao.Size = new Size(47, 23);
			this.KEY_douhao.TabIndex = 70;
			this.KEY_douhao.Text = "＜ ，";
			this.KEY_douhao.UseVisualStyleBackColor = true;
			this.KEY_douhao.Click += this.KEY_douhao_Click;
			this.KEY_juhao.Location = new Point(616, 152);
			this.KEY_juhao.Name = "KEY_juhao";
			this.KEY_juhao.Size = new Size(46, 23);
			this.KEY_juhao.TabIndex = 71;
			this.KEY_juhao.Text = "＞ .";
			this.KEY_juhao.UseVisualStyleBackColor = true;
			this.KEY_juhao.Click += this.KEY_juhao_Click;
			this.KEY_wenhao.Location = new Point(667, 152);
			this.KEY_wenhao.Name = "KEY_wenhao";
			this.KEY_wenhao.Size = new Size(45, 23);
			this.KEY_wenhao.TabIndex = 72;
			this.KEY_wenhao.Text = "?  /";
			this.KEY_wenhao.UseVisualStyleBackColor = true;
			this.KEY_wenhao.Click += this.KEY_wenhao_Click;
			this.KEY_jiantou_left.Location = new Point(667, 7);
			this.KEY_jiantou_left.Name = "KEY_jiantou_left";
			this.KEY_jiantou_left.Size = new Size(45, 23);
			this.KEY_jiantou_left.TabIndex = 73;
			this.KEY_jiantou_left.Text = "←";
			this.KEY_jiantou_left.UseVisualStyleBackColor = true;
			this.KEY_jiantou_left.Click += this.KEY_jiantou_left_Click;
			this.KEY_jiantou_Up.Location = new Point(668, 65);
			this.KEY_jiantou_Up.Name = "KEY_jiantou_Up";
			this.KEY_jiantou_Up.Size = new Size(45, 23);
			this.KEY_jiantou_Up.TabIndex = 74;
			this.KEY_jiantou_Up.Text = "↑";
			this.KEY_jiantou_Up.UseVisualStyleBackColor = true;
			this.KEY_jiantou_Up.Click += this.KEY_jiantou_Up_Click;
			this.KEY_jiantou_Down.Location = new Point(668, 94);
			this.KEY_jiantou_Down.Name = "KEY_jiantou_Down";
			this.KEY_jiantou_Down.Size = new Size(45, 23);
			this.KEY_jiantou_Down.TabIndex = 75;
			this.KEY_jiantou_Down.Text = "↓";
			this.KEY_jiantou_Down.UseVisualStyleBackColor = true;
			this.KEY_jiantou_Down.Click += this.KEY_jiantou_Down_Click;
			this.KEY_jiantou_right.Location = new Point(668, 36);
			this.KEY_jiantou_right.Name = "KEY_jiantou_right";
			this.KEY_jiantou_right.Size = new Size(45, 23);
			this.KEY_jiantou_right.TabIndex = 76;
			this.KEY_jiantou_right.Text = "→";
			this.KEY_jiantou_right.UseVisualStyleBackColor = true;
			this.KEY_jiantou_right.Click += this.KEY_jiantou_right_Click;
			this.KEY_add.Location = new Point(470, 181);
			this.KEY_add.Name = "KEY_add";
			this.KEY_add.Size = new Size(62, 23);
			this.KEY_add.TabIndex = 77;
			this.KEY_add.Text = "＋";
			this.KEY_add.UseVisualStyleBackColor = true;
			this.KEY_add.Click += this.KEY_add_Click;
			this.KEY_sub.Location = new Point(538, 181);
			this.KEY_sub.Name = "KEY_sub";
			this.KEY_sub.Size = new Size(53, 23);
			this.KEY_sub.TabIndex = 78;
			this.KEY_sub.Text = "－";
			this.KEY_sub.UseVisualStyleBackColor = true;
			this.KEY_sub.Click += this.KEY_sub_Click;
			this.KEY_multiply.Location = new Point(597, 181);
			this.KEY_multiply.Name = "KEY_multiply";
			this.KEY_multiply.Size = new Size(54, 23);
			this.KEY_multiply.TabIndex = 79;
			this.KEY_multiply.Text = "×";
			this.KEY_multiply.UseVisualStyleBackColor = true;
			this.KEY_multiply.Click += this.KEY_multiply_Click;
			this.KEY_DIV.Location = new Point(657, 181);
			this.KEY_DIV.Name = "KEY_DIV";
			this.KEY_DIV.Size = new Size(55, 23);
			this.KEY_DIV.TabIndex = 80;
			this.KEY_DIV.Text = "÷";
			this.KEY_DIV.UseVisualStyleBackColor = true;
			this.KEY_DIV.Click += this.KEY_DIV_Click;
			this.KEY_NUM.Location = new Point(5, 210);
			this.KEY_NUM.Name = "KEY_NUM";
			this.KEY_NUM.Size = new Size(95, 23);
			this.KEY_NUM.TabIndex = 91;
			this.KEY_NUM.Text = "NumLock";
			this.KEY_NUM.UseVisualStyleBackColor = true;
			this.KEY_NUM.Click += this.KEY_NUM_Click;
			this.KEY_MIN_0.Location = new Point(564, 210);
			this.KEY_MIN_0.Name = "KEY_MIN_0";
			this.KEY_MIN_0.Size = new Size(45, 23);
			this.KEY_MIN_0.TabIndex = 90;
			this.KEY_MIN_0.Text = "0";
			this.KEY_MIN_0.UseVisualStyleBackColor = true;
			this.KEY_MIN_0.Click += this.KEY_MIN_0_Click;
			this.KEY_MIN_9.Location = new Point(513, 210);
			this.KEY_MIN_9.Name = "KEY_MIN_9";
			this.KEY_MIN_9.Size = new Size(45, 23);
			this.KEY_MIN_9.TabIndex = 89;
			this.KEY_MIN_9.Text = "9";
			this.KEY_MIN_9.UseVisualStyleBackColor = true;
			this.KEY_MIN_9.Click += this.KEY_MIN_9_Click;
			this.KEY_MIN_8.Location = new Point(462, 210);
			this.KEY_MIN_8.Name = "KEY_MIN_8";
			this.KEY_MIN_8.Size = new Size(45, 23);
			this.KEY_MIN_8.TabIndex = 88;
			this.KEY_MIN_8.Text = "8";
			this.KEY_MIN_8.UseVisualStyleBackColor = true;
			this.KEY_MIN_8.Click += this.KEY_MIN_8_Click;
			this.KEY_MIN_7.Location = new Point(411, 210);
			this.KEY_MIN_7.Name = "KEY_MIN_7";
			this.KEY_MIN_7.Size = new Size(45, 23);
			this.KEY_MIN_7.TabIndex = 87;
			this.KEY_MIN_7.Text = "7";
			this.KEY_MIN_7.UseVisualStyleBackColor = true;
			this.KEY_MIN_7.Click += this.KEY_MIN_7_Click;
			this.KEY_MIN_6.Location = new Point(360, 210);
			this.KEY_MIN_6.Name = "KEY_MIN_6";
			this.KEY_MIN_6.Size = new Size(45, 23);
			this.KEY_MIN_6.TabIndex = 86;
			this.KEY_MIN_6.Text = "6";
			this.KEY_MIN_6.UseVisualStyleBackColor = true;
			this.KEY_MIN_6.Click += this.KEY_MIN_6_Click;
			this.KEY_MIN_5.Location = new Point(309, 210);
			this.KEY_MIN_5.Name = "KEY_MIN_5";
			this.KEY_MIN_5.Size = new Size(45, 23);
			this.KEY_MIN_5.TabIndex = 85;
			this.KEY_MIN_5.Text = "5";
			this.KEY_MIN_5.UseVisualStyleBackColor = true;
			this.KEY_MIN_5.Click += this.KEY_MIN_5_Click;
			this.KEY_MIN_4.Location = new Point(258, 210);
			this.KEY_MIN_4.Name = "KEY_MIN_4";
			this.KEY_MIN_4.Size = new Size(45, 23);
			this.KEY_MIN_4.TabIndex = 84;
			this.KEY_MIN_4.Text = "4";
			this.KEY_MIN_4.UseVisualStyleBackColor = true;
			this.KEY_MIN_4.Click += this.KEY_MIN_4_Click;
			this.KEY_MIN_3.Location = new Point(207, 210);
			this.KEY_MIN_3.Name = "KEY_MIN_3";
			this.KEY_MIN_3.Size = new Size(45, 23);
			this.KEY_MIN_3.TabIndex = 83;
			this.KEY_MIN_3.Text = "3";
			this.KEY_MIN_3.UseVisualStyleBackColor = true;
			this.KEY_MIN_3.Click += this.KEY_MIN_3_Click;
			this.KEY_MIN_2.Location = new Point(156, 210);
			this.KEY_MIN_2.Name = "KEY_MIN_2";
			this.KEY_MIN_2.Size = new Size(45, 23);
			this.KEY_MIN_2.TabIndex = 82;
			this.KEY_MIN_2.Text = "2";
			this.KEY_MIN_2.UseVisualStyleBackColor = true;
			this.KEY_MIN_2.Click += this.KEY_MIN_2_Click;
			this.KEY_MIN_1.Location = new Point(106, 210);
			this.KEY_MIN_1.Name = "KEY_MIN_1";
			this.KEY_MIN_1.Size = new Size(44, 23);
			this.KEY_MIN_1.TabIndex = 81;
			this.KEY_MIN_1.Text = "1";
			this.KEY_MIN_1.UseVisualStyleBackColor = true;
			this.KEY_MIN_1.Click += this.KEY_MIN_1_Click;
			this.KEY_MIN_Dot.Location = new Point(614, 210);
			this.KEY_MIN_Dot.Name = "KEY_MIN_Dot";
			this.KEY_MIN_Dot.Size = new Size(45, 23);
			this.KEY_MIN_Dot.TabIndex = 92;
			this.KEY_MIN_Dot.Text = "·";
			this.KEY_MIN_Dot.UseVisualStyleBackColor = true;
			this.KEY_MIN_Dot.Click += this.KEY_MIN_Dot_Click;
			this.KEY_CapsLock.Location = new Point(105, 152);
			this.KEY_CapsLock.Name = "KEY_CapsLock";
			this.KEY_CapsLock.Size = new Size(98, 23);
			this.KEY_CapsLock.TabIndex = 93;
			this.KEY_CapsLock.Text = "CapsLock";
			this.KEY_CapsLock.UseVisualStyleBackColor = true;
			this.KEY_CapsLock.Click += this.KEY_CapsLock_Click;
			this.KEY_SpaceKey.Location = new Point(291, 181);
			this.KEY_SpaceKey.Name = "KEY_SpaceKey";
			this.KEY_SpaceKey.Size = new Size(75, 23);
			this.KEY_SpaceKey.TabIndex = 94;
			this.KEY_SpaceKey.Text = "Space";
			this.KEY_SpaceKey.UseVisualStyleBackColor = true;
			this.KEY_SpaceKey.Click += this.KEY_SpaceKey_Click;
			this.KEY_ScrollLock.Location = new Point(86, 36);
			this.KEY_ScrollLock.Name = "KEY_ScrollLock";
			this.KEY_ScrollLock.Size = new Size(81, 23);
			this.KEY_ScrollLock.TabIndex = 95;
			this.KEY_ScrollLock.Text = "ScrollLock";
			this.KEY_ScrollLock.UseVisualStyleBackColor = true;
			this.KEY_ScrollLock.Click += this.KEY_ScrollLock_Click;
			this.KEY_Menu.Font = new Font("宋体", 14.25f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.KEY_Menu.Location = new Point(668, 123);
			this.KEY_Menu.Name = "KEY_Menu";
			this.KEY_Menu.Size = new Size(44, 23);
			this.KEY_Menu.TabIndex = 96;
			this.KEY_Menu.Text = "▤";
			this.KEY_Menu.UseVisualStyleBackColor = true;
			this.KEY_Menu.Click += this.KEY_Menu_Click;
			this.Key_Ctrl.Location = new Point(5, 181);
			this.Key_Ctrl.Name = "Key_Ctrl";
			this.Key_Ctrl.Size = new Size(62, 23);
			this.Key_Ctrl.TabIndex = 97;
			this.Key_Ctrl.Text = "Ctrl";
			this.Key_Ctrl.UseVisualStyleBackColor = true;
			this.Key_Ctrl.Click += this.Key_Ctrl_Click;
			this.Key_Shift.Location = new Point(73, 181);
			this.Key_Shift.Name = "Key_Shift";
			this.Key_Shift.Size = new Size(64, 23);
			this.Key_Shift.TabIndex = 98;
			this.Key_Shift.Text = "Shift";
			this.Key_Shift.UseVisualStyleBackColor = true;
			this.Key_Shift.Click += this.Key_Shift_Click;
			this.Key_Alt.Location = new Point(143, 181);
			this.Key_Alt.Name = "Key_Alt";
			this.Key_Alt.Size = new Size(60, 23);
			this.Key_Alt.TabIndex = 99;
			this.Key_Alt.Text = "Alt";
			this.Key_Alt.UseVisualStyleBackColor = true;
			this.Key_Alt.Click += this.Key_Alt_Click;
			this.Key_Win.Location = new Point(209, 181);
			this.Key_Win.Name = "Key_Win";
			this.Key_Win.Size = new Size(76, 23);
			this.Key_Win.TabIndex = 100;
			this.Key_Win.Text = "Win";
			this.Key_Win.UseVisualStyleBackColor = true;
			this.Key_Win.Click += this.Key_Win_Click;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.Key_Win);
			base.Controls.Add(this.Key_Alt);
			base.Controls.Add(this.Key_Shift);
			base.Controls.Add(this.Key_Ctrl);
			base.Controls.Add(this.KEY_Menu);
			base.Controls.Add(this.KEY_ScrollLock);
			base.Controls.Add(this.KEY_SpaceKey);
			base.Controls.Add(this.KEY_CapsLock);
			base.Controls.Add(this.KEY_MIN_Dot);
			base.Controls.Add(this.KEY_NUM);
			base.Controls.Add(this.KEY_MIN_0);
			base.Controls.Add(this.KEY_MIN_9);
			base.Controls.Add(this.KEY_MIN_8);
			base.Controls.Add(this.KEY_MIN_7);
			base.Controls.Add(this.KEY_MIN_6);
			base.Controls.Add(this.KEY_MIN_5);
			base.Controls.Add(this.KEY_MIN_4);
			base.Controls.Add(this.KEY_MIN_3);
			base.Controls.Add(this.KEY_MIN_2);
			base.Controls.Add(this.KEY_MIN_1);
			base.Controls.Add(this.KEY_DIV);
			base.Controls.Add(this.KEY_multiply);
			base.Controls.Add(this.KEY_sub);
			base.Controls.Add(this.KEY_add);
			base.Controls.Add(this.KEY_jiantou_right);
			base.Controls.Add(this.KEY_jiantou_Down);
			base.Controls.Add(this.KEY_jiantou_Up);
			base.Controls.Add(this.KEY_jiantou_left);
			base.Controls.Add(this.KEY_wenhao);
			base.Controls.Add(this.KEY_juhao);
			base.Controls.Add(this.KEY_douhao);
			base.Controls.Add(this.KEY_bolanghao);
			base.Controls.Add(this.KEY_Enter);
			base.Controls.Add(this.KEY_yinghao);
			base.Controls.Add(this.KEY_fenhao);
			base.Controls.Add(this.KEY_shu);
			base.Controls.Add(this.KEY_kuohao2);
			base.Controls.Add(this.KEY_kuohao);
			base.Controls.Add(this.KEY_Tabel);
			base.Controls.Add(this.KEY_BACKSPACE);
			base.Controls.Add(this.KEY_ADDADD);
			base.Controls.Add(this.KEY_SubSub);
			base.Controls.Add(this.KEY_End);
			base.Controls.Add(this.KEY_PgDn);
			base.Controls.Add(this.KEY_PgUg);
			base.Controls.Add(this.KEY_HOME);
			base.Controls.Add(this.KEY_DEL);
			base.Controls.Add(this.KEY_INS);
			base.Controls.Add(this.KEY_PauseBreak);
			base.Controls.Add(this.KEY_PrtSc);
			base.Controls.Add(this.KEY_ESC);
			base.Controls.Add(this.KEY_F12);
			base.Controls.Add(this.KEY_F11);
			base.Controls.Add(this.KEY_F10);
			base.Controls.Add(this.KEY_F9);
			base.Controls.Add(this.KEY_F8);
			base.Controls.Add(this.KEY_F7);
			base.Controls.Add(this.KEY_F6);
			base.Controls.Add(this.KEY_F5);
			base.Controls.Add(this.KEY_F4);
			base.Controls.Add(this.KEY_F3);
			base.Controls.Add(this.KEY_F2);
			base.Controls.Add(this.KEY_F1);
			base.Controls.Add(this.KEY_0);
			base.Controls.Add(this.KEY_8);
			base.Controls.Add(this.KEY_7);
			base.Controls.Add(this.KEY_6);
			base.Controls.Add(this.KEY_5);
			base.Controls.Add(this.KEY_4);
			base.Controls.Add(this.KEY_3);
			base.Controls.Add(this.KEY_2);
			base.Controls.Add(this.KEY_1);
			base.Controls.Add(this.KEY_9);
			base.Controls.Add(this.KEY_Z);
			base.Controls.Add(this.KEY_Y);
			base.Controls.Add(this.KEY_X);
			base.Controls.Add(this.KEY_W);
			base.Controls.Add(this.KEY_V);
			base.Controls.Add(this.KEY_U);
			base.Controls.Add(this.KEY_T);
			base.Controls.Add(this.KEY_S);
			base.Controls.Add(this.KEY_R);
			base.Controls.Add(this.KEY_Q);
			base.Controls.Add(this.KEY_P);
			base.Controls.Add(this.KEY_O);
			base.Controls.Add(this.KEY_N);
			base.Controls.Add(this.KEY_M);
			base.Controls.Add(this.KEY_L);
			base.Controls.Add(this.KEY_K);
			base.Controls.Add(this.KEY_J);
			base.Controls.Add(this.KEY_I);
			base.Controls.Add(this.KEY_H);
			base.Controls.Add(this.KEY_G);
			base.Controls.Add(this.KEY_F);
			base.Controls.Add(this.KEY_E);
			base.Controls.Add(this.KEY_D);
			base.Controls.Add(this.KEY_C);
			base.Controls.Add(this.KEY_B);
			base.Controls.Add(this.KEY_A);
			base.Name = "BasicKeys";
			base.Size = new Size(760, 385);
			base.ResumeLayout(false);
		}

		// Token: 0x0400009C RID: 156
		private IContainer components;

		// Token: 0x0400009D RID: 157
		private Button KEY_A;

		// Token: 0x0400009E RID: 158
		private Button KEY_B;

		// Token: 0x0400009F RID: 159
		private Button KEY_C;

		// Token: 0x040000A0 RID: 160
		private Button KEY_D;

		// Token: 0x040000A1 RID: 161
		private Button KEY_E;

		// Token: 0x040000A2 RID: 162
		private Button KEY_F;

		// Token: 0x040000A3 RID: 163
		private Button KEY_G;

		// Token: 0x040000A4 RID: 164
		private Button KEY_H;

		// Token: 0x040000A5 RID: 165
		private Button KEY_I;

		// Token: 0x040000A6 RID: 166
		private Button KEY_J;

		// Token: 0x040000A7 RID: 167
		private Button KEY_K;

		// Token: 0x040000A8 RID: 168
		private Button KEY_W;

		// Token: 0x040000A9 RID: 169
		private Button KEY_V;

		// Token: 0x040000AA RID: 170
		private Button KEY_U;

		// Token: 0x040000AB RID: 171
		private Button KEY_T;

		// Token: 0x040000AC RID: 172
		private Button KEY_S;

		// Token: 0x040000AD RID: 173
		private Button KEY_R;

		// Token: 0x040000AE RID: 174
		private Button KEY_Q;

		// Token: 0x040000AF RID: 175
		private Button KEY_P;

		// Token: 0x040000B0 RID: 176
		private Button KEY_O;

		// Token: 0x040000B1 RID: 177
		private Button KEY_N;

		// Token: 0x040000B2 RID: 178
		private Button KEY_M;

		// Token: 0x040000B3 RID: 179
		private Button KEY_L;

		// Token: 0x040000B4 RID: 180
		private Button KEY_8;

		// Token: 0x040000B5 RID: 181
		private Button KEY_7;

		// Token: 0x040000B6 RID: 182
		private Button KEY_6;

		// Token: 0x040000B7 RID: 183
		private Button KEY_5;

		// Token: 0x040000B8 RID: 184
		private Button KEY_4;

		// Token: 0x040000B9 RID: 185
		private Button KEY_3;

		// Token: 0x040000BA RID: 186
		private Button KEY_2;

		// Token: 0x040000BB RID: 187
		private Button KEY_1;

		// Token: 0x040000BC RID: 188
		private Button KEY_9;

		// Token: 0x040000BD RID: 189
		private Button KEY_Z;

		// Token: 0x040000BE RID: 190
		private Button KEY_Y;

		// Token: 0x040000BF RID: 191
		private Button KEY_X;

		// Token: 0x040000C0 RID: 192
		private Button KEY_0;

		// Token: 0x040000C1 RID: 193
		private Button KEY_F12;

		// Token: 0x040000C2 RID: 194
		private Button KEY_F11;

		// Token: 0x040000C3 RID: 195
		private Button KEY_F10;

		// Token: 0x040000C4 RID: 196
		private Button KEY_F9;

		// Token: 0x040000C5 RID: 197
		private Button KEY_F8;

		// Token: 0x040000C6 RID: 198
		private Button KEY_F7;

		// Token: 0x040000C7 RID: 199
		private Button KEY_F6;

		// Token: 0x040000C8 RID: 200
		private Button KEY_F5;

		// Token: 0x040000C9 RID: 201
		private Button KEY_F4;

		// Token: 0x040000CA RID: 202
		private Button KEY_F3;

		// Token: 0x040000CB RID: 203
		private Button KEY_F2;

		// Token: 0x040000CC RID: 204
		private Button KEY_F1;

		// Token: 0x040000CD RID: 205
		private Button KEY_ESC;

		// Token: 0x040000CE RID: 206
		private Button KEY_PrtSc;

		// Token: 0x040000CF RID: 207
		private Button KEY_PauseBreak;

		// Token: 0x040000D0 RID: 208
		private Button KEY_INS;

		// Token: 0x040000D1 RID: 209
		private Button KEY_DEL;

		// Token: 0x040000D2 RID: 210
		private Button KEY_HOME;

		// Token: 0x040000D3 RID: 211
		private Button KEY_PgUg;

		// Token: 0x040000D4 RID: 212
		private Button KEY_PgDn;

		// Token: 0x040000D5 RID: 213
		private Button KEY_End;

		// Token: 0x040000D6 RID: 214
		private Button KEY_SubSub;

		// Token: 0x040000D7 RID: 215
		private Button KEY_ADDADD;

		// Token: 0x040000D8 RID: 216
		private Button KEY_BACKSPACE;

		// Token: 0x040000D9 RID: 217
		private Button KEY_Tabel;

		// Token: 0x040000DA RID: 218
		private Button KEY_kuohao;

		// Token: 0x040000DB RID: 219
		private Button KEY_kuohao2;

		// Token: 0x040000DC RID: 220
		private Button KEY_shu;

		// Token: 0x040000DD RID: 221
		private Button KEY_fenhao;

		// Token: 0x040000DE RID: 222
		private Button KEY_yinghao;

		// Token: 0x040000DF RID: 223
		private Button KEY_Enter;

		// Token: 0x040000E0 RID: 224
		private Button KEY_bolanghao;

		// Token: 0x040000E1 RID: 225
		private Button KEY_douhao;

		// Token: 0x040000E2 RID: 226
		private Button KEY_juhao;

		// Token: 0x040000E3 RID: 227
		private Button KEY_wenhao;

		// Token: 0x040000E4 RID: 228
		private Button KEY_jiantou_left;

		// Token: 0x040000E5 RID: 229
		private Button KEY_jiantou_Up;

		// Token: 0x040000E6 RID: 230
		private Button KEY_jiantou_Down;

		// Token: 0x040000E7 RID: 231
		private Button KEY_jiantou_right;

		// Token: 0x040000E8 RID: 232
		private Button KEY_add;

		// Token: 0x040000E9 RID: 233
		private Button KEY_sub;

		// Token: 0x040000EA RID: 234
		private Button KEY_multiply;

		// Token: 0x040000EB RID: 235
		private Button KEY_DIV;

		// Token: 0x040000EC RID: 236
		private Button KEY_NUM;

		// Token: 0x040000ED RID: 237
		private Button KEY_MIN_0;

		// Token: 0x040000EE RID: 238
		private Button KEY_MIN_9;

		// Token: 0x040000EF RID: 239
		private Button KEY_MIN_8;

		// Token: 0x040000F0 RID: 240
		private Button KEY_MIN_7;

		// Token: 0x040000F1 RID: 241
		private Button KEY_MIN_6;

		// Token: 0x040000F2 RID: 242
		private Button KEY_MIN_5;

		// Token: 0x040000F3 RID: 243
		private Button KEY_MIN_4;

		// Token: 0x040000F4 RID: 244
		private Button KEY_MIN_3;

		// Token: 0x040000F5 RID: 245
		private Button KEY_MIN_2;

		// Token: 0x040000F6 RID: 246
		private Button KEY_MIN_1;

		// Token: 0x040000F7 RID: 247
		private Button KEY_MIN_Dot;

		// Token: 0x040000F8 RID: 248
		private Button KEY_CapsLock;

		// Token: 0x040000F9 RID: 249
		private Button KEY_SpaceKey;

		// Token: 0x040000FA RID: 250
		private Button KEY_ScrollLock;

		// Token: 0x040000FB RID: 251
		private Button KEY_Menu;

		// Token: 0x040000FC RID: 252
		private Button Key_Ctrl;

		// Token: 0x040000FD RID: 253
		private Button Key_Shift;

		// Token: 0x040000FE RID: 254
		private Button Key_Alt;

		// Token: 0x040000FF RID: 255
		private Button Key_Win;
	}
}
