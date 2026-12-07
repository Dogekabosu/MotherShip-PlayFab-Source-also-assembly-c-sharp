using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200017C RID: 380
	[Serializable]
	public class AbortFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x040007D0 RID: 2000
		public EntityKey Entity;

		// Token: 0x040007D1 RID: 2001
		public List<string> FileNames;

		// Token: 0x040007D2 RID: 2002
		public int? ProfileVersion;
	}
}
