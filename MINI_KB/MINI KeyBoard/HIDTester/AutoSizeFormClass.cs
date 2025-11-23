using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x0200000F RID: 15
	internal class AutoSizeFormClass
	{
		// Token: 0x06000027 RID: 39 RVA: 0x000026A4 File Offset: 0x000008A4
		public void controllInitializeSize(Control mForm)
		{
			AutoSizeFormClass.controlRect controlRect;
			controlRect.Left = mForm.Left;
			controlRect.Top = mForm.Top;
			controlRect.Width = mForm.Width;
			controlRect.Height = mForm.Height;
			this.oldCtrl.Add(controlRect);
			this.AddControl(mForm);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000026F8 File Offset: 0x000008F8
		private void AddControl(Control ctl)
		{
			foreach (object obj in ctl.Controls)
			{
				Control control = (Control)obj;
				AutoSizeFormClass.controlRect controlRect;
				controlRect.Left = control.Left;
				controlRect.Top = control.Top;
				controlRect.Width = control.Width;
				controlRect.Height = control.Height;
				this.oldCtrl.Add(controlRect);
				if (control.Controls.Count > 0)
				{
					this.AddControl(control);
				}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000027A0 File Offset: 0x000009A0
		public void controlAutoSize(Control mForm)
		{
			if (this.ctrlNo == 0)
			{
				AutoSizeFormClass.controlRect controlRect;
				controlRect.Left = 0;
				controlRect.Top = 0;
				controlRect.Width = mForm.PreferredSize.Width;
				controlRect.Height = mForm.PreferredSize.Height;
				this.oldCtrl.Add(controlRect);
				this.AddControl(mForm);
			}
			float num = (float)mForm.Width / (float)this.oldCtrl[0].Width;
			float num2 = (float)mForm.Height / (float)this.oldCtrl[0].Height;
			this.ctrlNo = 1;
			this.AutoScaleControl(mForm, num, num2);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002848 File Offset: 0x00000A48
		private void AutoScaleControl(Control ctl, float wScale, float hScale)
		{
			foreach (object obj in ctl.Controls)
			{
				Control control = (Control)obj;
				int left = this.oldCtrl[this.ctrlNo].Left;
				int top = this.oldCtrl[this.ctrlNo].Top;
				int width = this.oldCtrl[this.ctrlNo].Width;
				int height = this.oldCtrl[this.ctrlNo].Height;
				control.Left = (int)((float)left * wScale);
				control.Top = (int)((float)top * hScale);
				control.Width = (int)((float)width * wScale);
				control.Height = (int)((float)height * hScale);
				this.ctrlNo++;
				if (control.Controls.Count > 0)
				{
					this.AutoScaleControl(control, wScale, hScale);
				}
				if (ctl is DataGridView)
				{
					DataGridView dataGridView = ctl as DataGridView;
					Cursor.Current = Cursors.WaitCursor;
					int num = 0;
					for (int i = 0; i < dataGridView.Columns.Count; i++)
					{
						dataGridView.AutoResizeColumn(i, DataGridViewAutoSizeColumnMode.AllCells);
						num += dataGridView.Columns[i].Width;
					}
					if (num >= ctl.Size.Width)
					{
						dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
					}
					else
					{
						dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
					}
					Cursor.Current = Cursors.Default;
				}
			}
		}

		// Token: 0x04000050 RID: 80
		public List<AutoSizeFormClass.controlRect> oldCtrl = new List<AutoSizeFormClass.controlRect>();

		// Token: 0x04000051 RID: 81
		private int ctrlNo;

		// Token: 0x0200001D RID: 29
		public struct controlRect
		{
			// Token: 0x04000139 RID: 313
			public int Left;

			// Token: 0x0400013A RID: 314
			public int Top;

			// Token: 0x0400013B RID: 315
			public int Width;

			// Token: 0x0400013C RID: 316
			public int Height;
		}
	}
}
