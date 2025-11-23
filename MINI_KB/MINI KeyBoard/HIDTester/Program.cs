using System;
using System.Windows.Forms;

namespace HIDTester
{
	// Token: 0x02000015 RID: 21
	internal static class Program
	{
		// Token: 0x06000081 RID: 129 RVA: 0x000061EA File Offset: 0x000043EA
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new FormMain());
		}
	}
}
