using System;

namespace PlayFab
{
	// Token: 0x02000044 RID: 68
	[Flags]
	public enum PlayFabLogLevel
	{
		// Token: 0x04000406 RID: 1030
		None = 0,
		// Token: 0x04000407 RID: 1031
		Debug = 1,
		// Token: 0x04000408 RID: 1032
		Info = 2,
		// Token: 0x04000409 RID: 1033
		Warning = 4,
		// Token: 0x0400040A RID: 1034
		Error = 8,
		// Token: 0x0400040B RID: 1035
		All = 15
	}
}
