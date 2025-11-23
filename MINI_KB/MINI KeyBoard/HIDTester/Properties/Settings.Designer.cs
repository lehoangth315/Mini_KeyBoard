using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace HIDTester.Properties
{
	// Token: 0x0200001A RID: 26
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "16.10.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000D391 File Offset: 0x0000B591
		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000D398 File Offset: 0x0000B598
		[ApplicationScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("en-US")]
		public string DefaultLanguage
		{
			get
			{
				return (string)this["DefaultLanguage"];
			}
		}

		// Token: 0x0400012E RID: 302
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
