using System;
using System.Runtime.InteropServices;

namespace HID
{
	// Token: 0x0200000E RID: 14
	public struct DEV_BROADCAST_DEVICEINTERFACE
	{
		// Token: 0x0400004B RID: 75
		public int dbcc_size;

		// Token: 0x0400004C RID: 76
		public int dbcc_devicetype;

		// Token: 0x0400004D RID: 77
		public int dbcc_reserved;

		// Token: 0x0400004E RID: 78
		public Guid dbcc_classguid;

		// Token: 0x0400004F RID: 79
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 255)]
		public string dbcc_name;
	}
}
