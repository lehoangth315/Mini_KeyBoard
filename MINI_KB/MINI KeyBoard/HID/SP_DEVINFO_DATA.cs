using System;
using System.Runtime.InteropServices;

namespace HID
{
	// Token: 0x02000006 RID: 6
	[StructLayout(LayoutKind.Sequential)]
	public class SP_DEVINFO_DATA
	{
		// Token: 0x04000017 RID: 23
		public int cbSize = Marshal.SizeOf(typeof(SP_DEVINFO_DATA));

		// Token: 0x04000018 RID: 24
		public Guid classGuid = Guid.Empty;

		// Token: 0x04000019 RID: 25
		public int devInst;

		// Token: 0x0400001A RID: 26
		public int reserved;
	}
}
