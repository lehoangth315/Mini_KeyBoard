using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000012 RID: 18
	public class LayerFun : UserControl
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00005289 File Offset: 0x00003489
		public LayerFun()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005297 File Offset: 0x00003497
		private void KEY_FunLayer1_CheckedChanged(object sender, EventArgs e)
		{
			if (this.KEY_FunLayer1.Checked)
			{
				FormMain.KeyParam.KEY_Cur_Layer = 1;
				FormMain.KeyParam.PageBet_Inte_Cmd = 1;
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000052B2 File Offset: 0x000034B2
		private void KEY_FunLayer2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.KEY_FunLayer2.Checked)
			{
				FormMain.KeyParam.KEY_Cur_Layer = 2;
				FormMain.KeyParam.PageBet_Inte_Cmd = 1;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000052CD File Offset: 0x000034CD
		private void KEY_FunLayer3_CheckedChanged(object sender, EventArgs e)
		{
			if (this.KEY_FunLayer3.Checked)
			{
				FormMain.KeyParam.KEY_Cur_Layer = 3;
				FormMain.KeyParam.PageBet_Inte_Cmd = 1;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000052E8 File Offset: 0x000034E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005308 File Offset: 0x00003508
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(LayerFun));
			this.KEY_Layer1 = new RadioButton();
			this.KEY_Layer2 = new RadioButton();
			this.KEY_Layer3 = new RadioButton();
			this.KEY_FunLayer1 = new RadioButton();
			this.KEY_FunLayer2 = new RadioButton();
			this.KEY_FunLayer3 = new RadioButton();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.KEY_Layer1, "KEY_Layer1");
			this.KEY_Layer1.Name = "KEY_Layer1";
			componentResourceManager.ApplyResources(this.KEY_Layer2, "KEY_Layer2");
			this.KEY_Layer2.Name = "KEY_Layer2";
			componentResourceManager.ApplyResources(this.KEY_Layer3, "KEY_Layer3");
			this.KEY_Layer3.Name = "KEY_Layer3";
			componentResourceManager.ApplyResources(this.KEY_FunLayer1, "KEY_FunLayer1");
			this.KEY_FunLayer1.Checked = true;
			this.KEY_FunLayer1.Name = "KEY_FunLayer1";
			this.KEY_FunLayer1.TabStop = true;
			this.KEY_FunLayer1.UseVisualStyleBackColor = true;
			this.KEY_FunLayer1.CheckedChanged += this.KEY_FunLayer1_CheckedChanged;
			componentResourceManager.ApplyResources(this.KEY_FunLayer2, "KEY_FunLayer2");
			this.KEY_FunLayer2.Name = "KEY_FunLayer2";
			this.KEY_FunLayer2.TabStop = true;
			this.KEY_FunLayer2.UseVisualStyleBackColor = true;
			this.KEY_FunLayer2.CheckedChanged += this.KEY_FunLayer2_CheckedChanged;
			componentResourceManager.ApplyResources(this.KEY_FunLayer3, "KEY_FunLayer3");
			this.KEY_FunLayer3.Name = "KEY_FunLayer3";
			this.KEY_FunLayer3.TabStop = true;
			this.KEY_FunLayer3.UseVisualStyleBackColor = true;
			this.KEY_FunLayer3.CheckedChanged += this.KEY_FunLayer3_CheckedChanged;
			componentResourceManager.ApplyResources(this, "$this");
			base.Controls.Add(this.KEY_FunLayer3);
			base.Controls.Add(this.KEY_FunLayer2);
			base.Controls.Add(this.KEY_FunLayer1);
			this.ForeColor = SystemColors.InactiveCaptionText;
			base.Name = "LayerFun";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000085 RID: 133
		private IContainer components;

		// Token: 0x04000086 RID: 134
		private RadioButton KEY_Layer1;

		// Token: 0x04000087 RID: 135
		private RadioButton KEY_Layer2;

		// Token: 0x04000088 RID: 136
		private RadioButton KEY_Layer3;

		// Token: 0x04000089 RID: 137
		private RadioButton KEY_FunLayer1;

		// Token: 0x0400008A RID: 138
		private RadioButton KEY_FunLayer2;

		// Token: 0x0400008B RID: 139
		private RadioButton KEY_FunLayer3;
	}
}
