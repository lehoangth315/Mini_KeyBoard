using System;

namespace HID
{
	// Token: 0x02000002 RID: 2
	public class report : EventArgs
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public report(byte id, byte[] arrayBuff)
		{
			this.reportID = id;
			this.reportBuff = arrayBuff;
		}

		// Token: 0x04000001 RID: 1
		public readonly byte reportID;

		// Token: 0x04000002 RID: 2
		public readonly byte[] reportBuff;
	}
}
