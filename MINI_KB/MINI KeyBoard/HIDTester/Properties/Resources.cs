using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace HIDTester.Properties
{
	// Token: 0x02000019 RID: 25
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00002076 File Offset: 0x00000276
		internal Resources()
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000D356 File Offset: 0x0000B556
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					Resources.resourceMan = new ResourceManager("HIDTester.Properties.Resources", typeof(Resources).Assembly);
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000D382 File Offset: 0x0000B582
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000D389 File Offset: 0x0000B589
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x0400012C RID: 300
		private static ResourceManager resourceMan;

		// Token: 0x0400012D RID: 301
		private static CultureInfo resourceCulture;
	}
}
