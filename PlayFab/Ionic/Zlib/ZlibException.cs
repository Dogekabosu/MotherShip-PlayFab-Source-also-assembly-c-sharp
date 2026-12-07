using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x02000014 RID: 20
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00008EA5 File Offset: 0x000070A5
		public ZlibException()
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00008EAD File Offset: 0x000070AD
		public ZlibException(string s) : base(s)
		{
		}
	}
}
