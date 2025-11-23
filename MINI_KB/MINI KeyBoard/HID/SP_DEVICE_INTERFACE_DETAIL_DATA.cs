using System;
using System.Runtime.InteropServices;

namespace HID
{
	// Token: 0x02000005 RID: 5
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	internal struct SP_DEVICE_INTERFACE_DETAIL_DATA
	{
		// Token: 0x04000015 RID: 21
		internal int cbSize;

		// Token: 0x04000016 RID: 22
		internal short devicePath;
	}
}
