using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000014 RID: 20
	public class MouseKey : UserControl
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00005862 File Offset: 0x00003A62
		public MouseKey()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005870 File Offset: 0x00003A70
		private void KEY_Colour_Init()
		{
			int num = 152;
			int num2 = 251;
			int num3 = 152;
			this.KEY_Mouse_Left.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_Mouse_Centre.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_Mouse_Right.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_MOUSE_WHEEL_ADD.BackColor = Color.FromArgb(num, num2, num3);
			this.KEY_MOUSE_WHEEL_SUB.BackColor = Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000058EE File Offset: 0x00003AEE
		private void MouseGeneral_Char_Set()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 3;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005908 File Offset: 0x00003B08
		private void KEY_Mouse_Left_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 1;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 0;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mouse_Left.Text;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000596C File Offset: 0x00003B6C
		private void KEY_Mouse_Centre_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 4;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 0;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mouse_Centre.Text;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000059D0 File Offset: 0x00003BD0
		private void KEY_Mouse_Right_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 2;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 0;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mouse_Right.Text;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00005A34 File Offset: 0x00003C34
		private void KEY_MOUSE_WHEEL_ADD_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 1;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_MOUSE_WHEEL_ADD.Text;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005A98 File Offset: 0x00003C98
		private void KEY_MOUSE_WHEEL_SUB_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = byte.MaxValue;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_MOUSE_WHEEL_SUB.Text;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005B00 File Offset: 0x00003D00
		private void Ctrl_Mouse_wheel_Up_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 1;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 1;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Ctrl_Mouse_wheel_Up.Text;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005B70 File Offset: 0x00003D70
		private void Ctrl_Mouse_wheel_Down_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = byte.MaxValue;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 1;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Ctrl_Mouse_wheel_Down.Text;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005BE4 File Offset: 0x00003DE4
		private void Shift_Mouse_wheel_Up_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 1;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 2;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Shift_Mouse_wheel_Up.Text;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005C54 File Offset: 0x00003E54
		private void Shift_Mouse_wheel_Down_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = byte.MaxValue;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 2;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Shift_Mouse_wheel_Down.Text;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005CC8 File Offset: 0x00003EC8
		private void Alt_Mouse_wheel_Up_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = 1;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 4;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Alt_Mouse_wheel_Up.Text;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005D38 File Offset: 0x00003F38
		private void Alt_Mouse_wheel_Down_Click(object sender, EventArgs e)
		{
			this.MouseGeneral_Char_Set();
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 2)] = 0;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 3)] = byte.MaxValue;
			FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 4)] = 4;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.Alt_Mouse_wheel_Down.Text;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005DAB File Offset: 0x00003FAB
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005DCC File Offset: 0x00003FCC
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MouseKey));
			this.KEY_Mouse_Left = new Button();
			this.KEY_Mouse_Right = new Button();
			this.KEY_Mouse_Centre = new Button();
			this.KEY_MOUSE_WHEEL_ADD = new Button();
			this.KEY_MOUSE_WHEEL_SUB = new Button();
			this.Ctrl_Mouse_wheel_Up = new Button();
			this.Ctrl_Mouse_wheel_Down = new Button();
			this.Shift_Mouse_wheel_Up = new Button();
			this.Shift_Mouse_wheel_Down = new Button();
			this.Alt_Mouse_wheel_Up = new Button();
			this.Alt_Mouse_wheel_Down = new Button();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.KEY_Mouse_Left, "KEY_Mouse_Left");
			this.KEY_Mouse_Left.Name = "KEY_Mouse_Left";
			this.KEY_Mouse_Left.UseVisualStyleBackColor = true;
			this.KEY_Mouse_Left.Click += this.KEY_Mouse_Left_Click;
			componentResourceManager.ApplyResources(this.KEY_Mouse_Right, "KEY_Mouse_Right");
			this.KEY_Mouse_Right.Name = "KEY_Mouse_Right";
			this.KEY_Mouse_Right.UseVisualStyleBackColor = true;
			this.KEY_Mouse_Right.Click += this.KEY_Mouse_Right_Click;
			componentResourceManager.ApplyResources(this.KEY_Mouse_Centre, "KEY_Mouse_Centre");
			this.KEY_Mouse_Centre.Name = "KEY_Mouse_Centre";
			this.KEY_Mouse_Centre.UseVisualStyleBackColor = true;
			this.KEY_Mouse_Centre.Click += this.KEY_Mouse_Centre_Click;
			componentResourceManager.ApplyResources(this.KEY_MOUSE_WHEEL_ADD, "KEY_MOUSE_WHEEL_ADD");
			this.KEY_MOUSE_WHEEL_ADD.Name = "KEY_MOUSE_WHEEL_ADD";
			this.KEY_MOUSE_WHEEL_ADD.UseVisualStyleBackColor = true;
			this.KEY_MOUSE_WHEEL_ADD.Click += this.KEY_MOUSE_WHEEL_ADD_Click;
			componentResourceManager.ApplyResources(this.KEY_MOUSE_WHEEL_SUB, "KEY_MOUSE_WHEEL_SUB");
			this.KEY_MOUSE_WHEEL_SUB.Name = "KEY_MOUSE_WHEEL_SUB";
			this.KEY_MOUSE_WHEEL_SUB.UseVisualStyleBackColor = true;
			this.KEY_MOUSE_WHEEL_SUB.Click += this.KEY_MOUSE_WHEEL_SUB_Click;
			componentResourceManager.ApplyResources(this.Ctrl_Mouse_wheel_Up, "Ctrl_Mouse_wheel_Up");
			this.Ctrl_Mouse_wheel_Up.Name = "Ctrl_Mouse_wheel_Up";
			this.Ctrl_Mouse_wheel_Up.Click += this.Ctrl_Mouse_wheel_Up_Click;
			componentResourceManager.ApplyResources(this.Ctrl_Mouse_wheel_Down, "Ctrl_Mouse_wheel_Down");
			this.Ctrl_Mouse_wheel_Down.Name = "Ctrl_Mouse_wheel_Down";
			this.Ctrl_Mouse_wheel_Down.Click += this.Ctrl_Mouse_wheel_Down_Click;
			componentResourceManager.ApplyResources(this.Shift_Mouse_wheel_Up, "Shift_Mouse_wheel_Up");
			this.Shift_Mouse_wheel_Up.Name = "Shift_Mouse_wheel_Up";
			this.Shift_Mouse_wheel_Up.Click += this.Shift_Mouse_wheel_Up_Click;
			componentResourceManager.ApplyResources(this.Shift_Mouse_wheel_Down, "Shift_Mouse_wheel_Down");
			this.Shift_Mouse_wheel_Down.Name = "Shift_Mouse_wheel_Down";
			this.Shift_Mouse_wheel_Down.Click += this.Shift_Mouse_wheel_Down_Click;
			componentResourceManager.ApplyResources(this.Alt_Mouse_wheel_Up, "Alt_Mouse_wheel_Up");
			this.Alt_Mouse_wheel_Up.Name = "Alt_Mouse_wheel_Up";
			this.Alt_Mouse_wheel_Up.Click += this.Alt_Mouse_wheel_Up_Click;
			componentResourceManager.ApplyResources(this.Alt_Mouse_wheel_Down, "Alt_Mouse_wheel_Down");
			this.Alt_Mouse_wheel_Down.Name = "Alt_Mouse_wheel_Down";
			this.Alt_Mouse_wheel_Down.Click += this.Alt_Mouse_wheel_Down_Click;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.Alt_Mouse_wheel_Down);
			base.Controls.Add(this.Alt_Mouse_wheel_Up);
			base.Controls.Add(this.Shift_Mouse_wheel_Down);
			base.Controls.Add(this.Shift_Mouse_wheel_Up);
			base.Controls.Add(this.Ctrl_Mouse_wheel_Down);
			base.Controls.Add(this.Ctrl_Mouse_wheel_Up);
			base.Controls.Add(this.KEY_MOUSE_WHEEL_SUB);
			base.Controls.Add(this.KEY_MOUSE_WHEEL_ADD);
			base.Controls.Add(this.KEY_Mouse_Centre);
			base.Controls.Add(this.KEY_Mouse_Right);
			base.Controls.Add(this.KEY_Mouse_Left);
			base.Name = "MouseKey";
			base.ResumeLayout(false);
		}

		// Token: 0x04000090 RID: 144
		private IContainer components;

		// Token: 0x04000091 RID: 145
		private Button KEY_Mouse_Left;

		// Token: 0x04000092 RID: 146
		private Button KEY_Mouse_Right;

		// Token: 0x04000093 RID: 147
		private Button KEY_Mouse_Centre;

		// Token: 0x04000094 RID: 148
		private Button KEY_MOUSE_WHEEL_ADD;

		// Token: 0x04000095 RID: 149
		private Button KEY_MOUSE_WHEEL_SUB;

		// Token: 0x04000096 RID: 150
		private Button Ctrl_Mouse_wheel_Up;

		// Token: 0x04000097 RID: 151
		private Button Ctrl_Mouse_wheel_Down;

		// Token: 0x04000098 RID: 152
		private Button Shift_Mouse_wheel_Up;

		// Token: 0x04000099 RID: 153
		private Button Shift_Mouse_wheel_Down;

		// Token: 0x0400009A RID: 154
		private Button Alt_Mouse_wheel_Up;

		// Token: 0x0400009B RID: 155
		private Button Alt_Mouse_wheel_Down;
	}
}
