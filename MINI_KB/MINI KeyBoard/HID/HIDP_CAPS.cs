using System;
using System.Runtime.InteropServices;

namespace HID
{
	// Token: 0x02000009 RID: 9
	public struct HIDP_CAPS
	{
		// Token: 0x04000025 RID: 37
		public ushort Usage;

		// Token: 0x04000026 RID: 38
		public ushort UsagePage;

		// Token: 0x04000027 RID: 39
		public ushort InputReportByteLength;

		// Token: 0x04000028 RID: 40
		public ushort OutputReportByteLength;

		// Token: 0x04000029 RID: 41
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
		public ushort[] Reserved;

		// Token: 0x0400002A RID: 42
		public ushort NumberLinkCollectionNodes;

		// Token: 0x0400002B RID: 43
		public ushort NumberInputButtonCaps;

		// Token: 0x0400002C RID: 44
		public ushort NumberInputValueCaps;

		// Token: 0x0400002D RID: 45
		public ushort NumberInputDataIndices;

		// Token: 0x0400002E RID: 46
		public ushort NumberOutputButtonCaps;

		// Token: 0x0400002F RID: 47
		public ushort NumberOutputValueCaps;

		// Token: 0x04000030 RID: 48
		public ushort NumberOutputDataIndices;

		// Token: 0x04000031 RID: 49
		public ushort NumberFeatureButtonCaps;

		// Token: 0x04000032 RID: 50
		public ushort NumberFeatureValueCaps;

		// Token: 0x04000033 RID: 51
		public ushort NumberFeatureDataIndices;
	}
}
