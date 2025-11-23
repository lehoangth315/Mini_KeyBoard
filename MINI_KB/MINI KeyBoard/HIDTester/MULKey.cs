using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000018 RID: 24
	public class MULKey : UserControl
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0000CCA9 File Offset: 0x0000AEA9
		public MULKey()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000CCB7 File Offset: 0x0000AEB7
		private void MULGeneral_Char_Set()
		{
			byte[] data_Send_Buff = FormMain.KeyParam.Data_Send_Buff;
			byte keyType_Num = FormMain.KeyParam.KeyType_Num;
			data_Send_Buff[(int)keyType_Num] = data_Send_Buff[(int)keyType_Num] | 2;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000CCD0 File Offset: 0x0000AED0
		private void KEY_Play_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 64;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Play.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 4;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Play.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 205;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Play.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000CD74 File Offset: 0x0000AF74
		private void KEY_PreSong_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 128;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_PreSong.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 11;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_PreSong.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 182;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_PreSong.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000CE1C File Offset: 0x0000B01C
		private void KEY_NextSong_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 1;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_NextSong.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 10;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_NextSong.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 181;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_NextSong.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000CEC4 File Offset: 0x0000B0C4
		private void KEY_Mute_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 4;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mute.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)(FormMain.KeyParam.KEY_Char_Num + 1)] = 1;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mute.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 226;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_Mute.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000CF68 File Offset: 0x0000B168
		private void KEY_VolumeAdd_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 2;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeAdd.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 64;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeAdd.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 233;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeAdd.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000D00C File Offset: 0x0000B20C
		private void KEY_VolumeSub_Click(object sender, EventArgs e)
		{
			if (FormMain.KeyParam.ReportID == 0)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 1;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeSub.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			if (FormMain.KeyParam.ReportID == 2)
			{
				FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 128;
				FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeSub.Text;
				this.MULGeneral_Char_Set();
				return;
			}
			FormMain.KeyParam.Data_Send_Buff[(int)FormMain.KeyParam.KEY_Char_Num] = 234;
			FormMain.KeyParam.KeyChar[(int)(FormMain.KeyParam.KEY_Char_Num - 5)] = this.KEY_VolumeSub.Text;
			this.MULGeneral_Char_Set();
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MULKey));
			this.KEY_Play = new Button();
			this.KEY_VolumeAdd = new Button();
			this.KEY_VolumeSub = new Button();
			this.KEY_PreSong = new Button();
			this.KEY_NextSong = new Button();
			this.KEY_Mute = new Button();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.KEY_Play, "KEY_Play");
			this.KEY_Play.Name = "KEY_Play";
			this.KEY_Play.UseVisualStyleBackColor = true;
			this.KEY_Play.Click += this.KEY_Play_Click;
			componentResourceManager.ApplyResources(this.KEY_VolumeAdd, "KEY_VolumeAdd");
			this.KEY_VolumeAdd.Name = "KEY_VolumeAdd";
			this.KEY_VolumeAdd.UseVisualStyleBackColor = true;
			this.KEY_VolumeAdd.Click += this.KEY_VolumeAdd_Click;
			componentResourceManager.ApplyResources(this.KEY_VolumeSub, "KEY_VolumeSub");
			this.KEY_VolumeSub.Name = "KEY_VolumeSub";
			this.KEY_VolumeSub.UseVisualStyleBackColor = true;
			this.KEY_VolumeSub.Click += this.KEY_VolumeSub_Click;
			componentResourceManager.ApplyResources(this.KEY_PreSong, "KEY_PreSong");
			this.KEY_PreSong.Name = "KEY_PreSong";
			this.KEY_PreSong.UseVisualStyleBackColor = true;
			this.KEY_PreSong.Click += this.KEY_PreSong_Click;
			componentResourceManager.ApplyResources(this.KEY_NextSong, "KEY_NextSong");
			this.KEY_NextSong.Name = "KEY_NextSong";
			this.KEY_NextSong.UseVisualStyleBackColor = true;
			this.KEY_NextSong.Click += this.KEY_NextSong_Click;
			componentResourceManager.ApplyResources(this.KEY_Mute, "KEY_Mute");
			this.KEY_Mute.Name = "KEY_Mute";
			this.KEY_Mute.UseVisualStyleBackColor = true;
			this.KEY_Mute.Click += this.KEY_Mute_Click;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.KEY_Mute);
			base.Controls.Add(this.KEY_NextSong);
			base.Controls.Add(this.KEY_PreSong);
			base.Controls.Add(this.KEY_VolumeSub);
			base.Controls.Add(this.KEY_VolumeAdd);
			base.Controls.Add(this.KEY_Play);
			base.Name = "MULKey";
			base.ResumeLayout(false);
		}

		// Token: 0x04000125 RID: 293
		private IContainer components;

		// Token: 0x04000126 RID: 294
		private Button KEY_Play;

		// Token: 0x04000127 RID: 295
		private Button KEY_VolumeAdd;

		// Token: 0x04000128 RID: 296
		private Button KEY_VolumeSub;

		// Token: 0x04000129 RID: 297
		private Button KEY_PreSong;

		// Token: 0x0400012A RID: 298
		private Button KEY_NextSong;

		// Token: 0x0400012B RID: 299
		private Button KEY_Mute;
	}
}
