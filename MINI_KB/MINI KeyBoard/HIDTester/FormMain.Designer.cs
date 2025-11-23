namespace HIDTester
{
	// Token: 0x02000010 RID: 16
	public partial class FormMain : global::System.Windows.Forms.Form
	{
		// Token: 0x0600005C RID: 92 RVA: 0x0000440A File Offset: 0x0000260A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000442C File Offset: 0x0000262C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::HIDTester.FormMain));
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.stateLabel = new global::System.Windows.Forms.Label();
			this.fdToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.Download = new global::System.Windows.Forms.Button();
			this.KEY1 = new global::System.Windows.Forms.Button();
			this.KEY2 = new global::System.Windows.Forms.Button();
			this.KEY3 = new global::System.Windows.Forms.Button();
			this.KEY4 = new global::System.Windows.Forms.Button();
			this.K1_Left = new global::System.Windows.Forms.Button();
			this.K1_Centre = new global::System.Windows.Forms.Button();
			this.K1_Right = new global::System.Windows.Forms.Button();
			this.SetText = new global::System.Windows.Forms.TextBox();
			this.Key_Clear = new global::System.Windows.Forms.Button();
			this.KEY8 = new global::System.Windows.Forms.Button();
			this.KEY7 = new global::System.Windows.Forms.Button();
			this.KEY6 = new global::System.Windows.Forms.Button();
			this.KEY5 = new global::System.Windows.Forms.Button();
			this.KEY12 = new global::System.Windows.Forms.Button();
			this.KEY11 = new global::System.Windows.Forms.Button();
			this.KEY10 = new global::System.Windows.Forms.Button();
			this.KEY9 = new global::System.Windows.Forms.Button();
			this.KEY16 = new global::System.Windows.Forms.Button();
			this.KEY15 = new global::System.Windows.Forms.Button();
			this.KEY14 = new global::System.Windows.Forms.Button();
			this.KEY13 = new global::System.Windows.Forms.Button();
			this.K2_Right = new global::System.Windows.Forms.Button();
			this.K2_Centre = new global::System.Windows.Forms.Button();
			this.K2_Left = new global::System.Windows.Forms.Button();
			this.SetFunText = new global::System.Windows.Forms.TextBox();
			this.K3_Left = new global::System.Windows.Forms.Button();
			this.K3_Centre = new global::System.Windows.Forms.Button();
			this.K3_Right = new global::System.Windows.Forms.Button();
			this.flowLayoutPanel_LayerFun = new global::System.Windows.Forms.FlowLayoutPanel();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.label_Dowload_Dsp = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
			this.splitContainer1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.splitContainer1, "splitContainer1");
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Paint += new global::System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
			this.splitContainer1.Panel2.Paint += new global::System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
			componentResourceManager.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			componentResourceManager.ApplyResources(this.stateLabel, "stateLabel");
			this.stateLabel.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.stateLabel.Name = "stateLabel";
			this.fdToolStripMenuItem.Name = "fdToolStripMenuItem";
			componentResourceManager.ApplyResources(this.fdToolStripMenuItem, "fdToolStripMenuItem");
			componentResourceManager.ApplyResources(this.Download, "Download");
			this.Download.Name = "Download";
			this.Download.UseVisualStyleBackColor = true;
			this.Download.Click += new global::System.EventHandler(this.Download_Click);
			componentResourceManager.ApplyResources(this.KEY1, "KEY1");
			this.KEY1.Name = "KEY1";
			this.KEY1.UseVisualStyleBackColor = true;
			this.KEY1.Click += new global::System.EventHandler(this.KEY1_Click);
			componentResourceManager.ApplyResources(this.KEY2, "KEY2");
			this.KEY2.Name = "KEY2";
			this.KEY2.UseVisualStyleBackColor = true;
			this.KEY2.Click += new global::System.EventHandler(this.KEY2_Click);
			componentResourceManager.ApplyResources(this.KEY3, "KEY3");
			this.KEY3.Name = "KEY3";
			this.KEY3.UseVisualStyleBackColor = true;
			this.KEY3.Click += new global::System.EventHandler(this.KEY3_Click);
			componentResourceManager.ApplyResources(this.KEY4, "KEY4");
			this.KEY4.Name = "KEY4";
			this.KEY4.UseVisualStyleBackColor = true;
			this.KEY4.Click += new global::System.EventHandler(this.KEY4_Click);
			componentResourceManager.ApplyResources(this.K1_Left, "K1_Left");
			this.K1_Left.Name = "K1_Left";
			this.K1_Left.UseVisualStyleBackColor = true;
			this.K1_Left.Click += new global::System.EventHandler(this.K1_Left_Click);
			componentResourceManager.ApplyResources(this.K1_Centre, "K1_Centre");
			this.K1_Centre.Name = "K1_Centre";
			this.K1_Centre.UseVisualStyleBackColor = true;
			this.K1_Centre.Click += new global::System.EventHandler(this.K1_Centre_Click);
			componentResourceManager.ApplyResources(this.K1_Right, "K1_Right");
			this.K1_Right.Name = "K1_Right";
			this.K1_Right.UseVisualStyleBackColor = true;
			this.K1_Right.Click += new global::System.EventHandler(this.K1_Right_Click);
			componentResourceManager.ApplyResources(this.SetText, "SetText");
			this.SetText.Name = "SetText";
			componentResourceManager.ApplyResources(this.Key_Clear, "Key_Clear");
			this.Key_Clear.Name = "Key_Clear";
			this.Key_Clear.UseVisualStyleBackColor = true;
			this.Key_Clear.Click += new global::System.EventHandler(this.Key_Clear_Click);
			componentResourceManager.ApplyResources(this.KEY8, "KEY8");
			this.KEY8.Name = "KEY8";
			this.KEY8.UseVisualStyleBackColor = true;
			this.KEY8.Click += new global::System.EventHandler(this.KEY8_Click);
			componentResourceManager.ApplyResources(this.KEY7, "KEY7");
			this.KEY7.Name = "KEY7";
			this.KEY7.UseVisualStyleBackColor = true;
			this.KEY7.Click += new global::System.EventHandler(this.KEY7_Click);
			componentResourceManager.ApplyResources(this.KEY6, "KEY6");
			this.KEY6.Name = "KEY6";
			this.KEY6.UseVisualStyleBackColor = true;
			this.KEY6.Click += new global::System.EventHandler(this.KEY6_Click);
			componentResourceManager.ApplyResources(this.KEY5, "KEY5");
			this.KEY5.Name = "KEY5";
			this.KEY5.UseVisualStyleBackColor = true;
			this.KEY5.Click += new global::System.EventHandler(this.KEY5_Click);
			componentResourceManager.ApplyResources(this.KEY12, "KEY12");
			this.KEY12.Name = "KEY12";
			this.KEY12.UseVisualStyleBackColor = true;
			this.KEY12.Click += new global::System.EventHandler(this.KEY12_Click);
			componentResourceManager.ApplyResources(this.KEY11, "KEY11");
			this.KEY11.Name = "KEY11";
			this.KEY11.UseVisualStyleBackColor = true;
			this.KEY11.Click += new global::System.EventHandler(this.KEY11_Click);
			componentResourceManager.ApplyResources(this.KEY10, "KEY10");
			this.KEY10.Name = "KEY10";
			this.KEY10.UseVisualStyleBackColor = true;
			this.KEY10.Click += new global::System.EventHandler(this.KEY10_Click);
			componentResourceManager.ApplyResources(this.KEY9, "KEY9");
			this.KEY9.Name = "KEY9";
			this.KEY9.UseVisualStyleBackColor = true;
			this.KEY9.Click += new global::System.EventHandler(this.KEY9_Click);
			componentResourceManager.ApplyResources(this.KEY16, "KEY16");
			this.KEY16.Name = "KEY16";
			this.KEY16.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.KEY15, "KEY15");
			this.KEY15.Name = "KEY15";
			this.KEY15.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.KEY14, "KEY14");
			this.KEY14.Name = "KEY14";
			this.KEY14.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.KEY13, "KEY13");
			this.KEY13.Name = "KEY13";
			this.KEY13.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.K2_Right, "K2_Right");
			this.K2_Right.Name = "K2_Right";
			this.K2_Right.UseVisualStyleBackColor = true;
			this.K2_Right.Click += new global::System.EventHandler(this.K2_Right_Click);
			componentResourceManager.ApplyResources(this.K2_Centre, "K2_Centre");
			this.K2_Centre.Name = "K2_Centre";
			this.K2_Centre.UseVisualStyleBackColor = true;
			this.K2_Centre.Click += new global::System.EventHandler(this.K2_Centre_Click);
			componentResourceManager.ApplyResources(this.K2_Left, "K2_Left");
			this.K2_Left.Name = "K2_Left";
			this.K2_Left.UseVisualStyleBackColor = true;
			this.K2_Left.Click += new global::System.EventHandler(this.K2_Left_Click);
			componentResourceManager.ApplyResources(this.SetFunText, "SetFunText");
			this.SetFunText.Name = "SetFunText";
			this.SetFunText.TextChanged += new global::System.EventHandler(this.SetFunText_TextChanged);
			componentResourceManager.ApplyResources(this.K3_Left, "K3_Left");
			this.K3_Left.Name = "K3_Left";
			this.K3_Left.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.K3_Centre, "K3_Centre");
			this.K3_Centre.Name = "K3_Centre";
			this.K3_Centre.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.K3_Right, "K3_Right");
			this.K3_Right.Name = "K3_Right";
			this.K3_Right.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.flowLayoutPanel_LayerFun, "flowLayoutPanel_LayerFun");
			this.flowLayoutPanel_LayerFun.Name = "flowLayoutPanel_LayerFun";
			this.pictureBox1.BackColor = global::System.Drawing.Color.FromArgb(192, 192, 255);
			componentResourceManager.ApplyResources(this.pictureBox1, "pictureBox1");
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.label_Dowload_Dsp, "label_Dowload_Dsp");
			this.label_Dowload_Dsp.Name = "label_Dowload_Dsp";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.flowLayoutPanel1);
			base.Controls.Add(this.label_Dowload_Dsp);
			base.Controls.Add(this.flowLayoutPanel_LayerFun);
			base.Controls.Add(this.SetFunText);
			base.Controls.Add(this.K3_Right);
			base.Controls.Add(this.K3_Centre);
			base.Controls.Add(this.K3_Left);
			base.Controls.Add(this.K2_Right);
			base.Controls.Add(this.K2_Centre);
			base.Controls.Add(this.K2_Left);
			base.Controls.Add(this.KEY16);
			base.Controls.Add(this.KEY15);
			base.Controls.Add(this.KEY14);
			base.Controls.Add(this.KEY13);
			base.Controls.Add(this.KEY12);
			base.Controls.Add(this.KEY11);
			base.Controls.Add(this.KEY10);
			base.Controls.Add(this.KEY9);
			base.Controls.Add(this.KEY8);
			base.Controls.Add(this.KEY7);
			base.Controls.Add(this.KEY6);
			base.Controls.Add(this.KEY5);
			base.Controls.Add(this.Key_Clear);
			base.Controls.Add(this.SetText);
			base.Controls.Add(this.K1_Right);
			base.Controls.Add(this.K1_Centre);
			base.Controls.Add(this.K1_Left);
			base.Controls.Add(this.KEY4);
			base.Controls.Add(this.KEY3);
			base.Controls.Add(this.KEY2);
			base.Controls.Add(this.KEY1);
			base.Controls.Add(this.Download);
			base.Controls.Add(this.stateLabel);
			base.Controls.Add(this.splitContainer1);
			base.Controls.Add(this.pictureBox1);
			this.Cursor = global::System.Windows.Forms.Cursors.Default;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.Name = "FormMain";
			base.Load += new global::System.EventHandler(this.FormMain_Load);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400005D RID: 93
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400005E RID: 94
		private global::System.Windows.Forms.Label stateLabel;

		// Token: 0x0400005F RID: 95
		private global::System.Windows.Forms.ToolStripMenuItem fdToolStripMenuItem;

		// Token: 0x04000060 RID: 96
		private global::System.Windows.Forms.Button Download;

		// Token: 0x04000061 RID: 97
		private global::System.Windows.Forms.Button KEY1;

		// Token: 0x04000062 RID: 98
		private global::System.Windows.Forms.Button KEY2;

		// Token: 0x04000063 RID: 99
		private global::System.Windows.Forms.Button KEY3;

		// Token: 0x04000064 RID: 100
		private global::System.Windows.Forms.Button KEY4;

		// Token: 0x04000065 RID: 101
		private global::System.Windows.Forms.Button K1_Left;

		// Token: 0x04000066 RID: 102
		private global::System.Windows.Forms.Button K1_Centre;

		// Token: 0x04000067 RID: 103
		private global::System.Windows.Forms.Button K1_Right;

		// Token: 0x04000068 RID: 104
		private global::System.Windows.Forms.TextBox SetText;

		// Token: 0x04000069 RID: 105
		private global::System.Windows.Forms.Button Key_Clear;

		// Token: 0x0400006A RID: 106
		private global::System.Windows.Forms.Button KEY8;

		// Token: 0x0400006B RID: 107
		private global::System.Windows.Forms.Button KEY7;

		// Token: 0x0400006C RID: 108
		private global::System.Windows.Forms.Button KEY6;

		// Token: 0x0400006D RID: 109
		private global::System.Windows.Forms.Button KEY5;

		// Token: 0x0400006E RID: 110
		private global::System.Windows.Forms.Button KEY12;

		// Token: 0x0400006F RID: 111
		private global::System.Windows.Forms.Button KEY11;

		// Token: 0x04000070 RID: 112
		private global::System.Windows.Forms.Button KEY10;

		// Token: 0x04000071 RID: 113
		private global::System.Windows.Forms.Button KEY9;

		// Token: 0x04000072 RID: 114
		private global::System.Windows.Forms.Button KEY16;

		// Token: 0x04000073 RID: 115
		private global::System.Windows.Forms.Button KEY15;

		// Token: 0x04000074 RID: 116
		private global::System.Windows.Forms.Button KEY14;

		// Token: 0x04000075 RID: 117
		private global::System.Windows.Forms.Button KEY13;

		// Token: 0x04000076 RID: 118
		private global::System.Windows.Forms.Button K2_Right;

		// Token: 0x04000077 RID: 119
		private global::System.Windows.Forms.Button K2_Centre;

		// Token: 0x04000078 RID: 120
		private global::System.Windows.Forms.Button K2_Left;

		// Token: 0x04000079 RID: 121
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x0400007A RID: 122
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x0400007B RID: 123
		private global::System.Windows.Forms.TextBox SetFunText;

		// Token: 0x0400007C RID: 124
		private global::System.Windows.Forms.Button K3_Left;

		// Token: 0x0400007D RID: 125
		private global::System.Windows.Forms.Button K3_Centre;

		// Token: 0x0400007E RID: 126
		private global::System.Windows.Forms.Button K3_Right;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel_LayerFun;

		// Token: 0x04000080 RID: 128
		private global::System.Windows.Forms.PictureBox pictureBox1;

		// Token: 0x04000081 RID: 129
		private global::System.Windows.Forms.Label label_Dowload_Dsp;
	}
}
