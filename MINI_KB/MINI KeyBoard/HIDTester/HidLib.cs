using System;
using System.Collections.Generic;
using System.Linq;
using HidLibrary;

namespace HIDTester
{
	// Token: 0x02000011 RID: 17
	internal class HidLib
	{
		// Token: 0x0600005E RID: 94 RVA: 0x000050FC File Offset: 0x000032FC
		public bool Get_Dev_Sta()
		{
			return this.Dev_Sta;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005104 File Offset: 0x00003304
		public bool Connect_Device()
		{
			this.wDevice = HidDevices.Enumerate(4489).FirstOrDefault<HidDevice>();
			if (this.wDevice != null)
			{
				foreach (HidDevice hidDevice in HidDevices.Enumerate(4489).ToList<HidDevice>())
				{
					if (hidDevice.DevicePath.IndexOf("mi_01") != -1)
					{
						this.DeviceList.Add(hidDevice);
						this.wDevice = hidDevice;
						this.wDevice.OpenDevice();
						this.wDevice.MonitorDeviceEvents = true;
						this.Dev_Sta = true;
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000051C4 File Offset: 0x000033C4
		public bool Check_Disconnect()
		{
			if (!this.wDevice.IsConnected)
			{
				this.wDevice.CloseDevice();
				this.Dev_Sta = false;
				return false;
			}
			return true;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000051E8 File Offset: 0x000033E8
		public bool WriteDevice(byte id, byte[] arrayBuff)
		{
			HidReport hidReport = this.wDevice.CreateReport();
			hidReport.ReportId = id;
			hidReport.Data[0] = arrayBuff[0];
			hidReport.Data[1] = arrayBuff[1];
			hidReport.Data[2] = arrayBuff[2];
			hidReport.Data[3] = arrayBuff[3];
			hidReport.Data[4] = arrayBuff[4];
			hidReport.Data[5] = arrayBuff[5];
			hidReport.Data[6] = arrayBuff[6];
			hidReport.Data[7] = arrayBuff[7];
			return this.wDevice.WriteReport(hidReport, 500);
		}

		// Token: 0x04000082 RID: 130
		private bool Dev_Sta;

		// Token: 0x04000083 RID: 131
		private List<HidDevice> DeviceList = new List<HidDevice>();

		// Token: 0x04000084 RID: 132
		private HidDevice wDevice;
	}
}
