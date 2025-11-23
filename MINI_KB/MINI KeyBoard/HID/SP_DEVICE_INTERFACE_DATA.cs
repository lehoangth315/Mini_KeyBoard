using System;

namespace HID
{
	// Token: 0x02000004 RID: 4
	public struct SP_DEVICE_INTERFACE_DATA
	{
		// Token: 0x04000011 RID: 17
		public int cbSize;

		// Token: 0x04000012 RID: 18
		public Guid interfaceClassGuid;

		// Token: 0x04000013 RID: 19
		public int flags;

		// Token: 0x04000014 RID: 20
		public int reserved;
	}
}
