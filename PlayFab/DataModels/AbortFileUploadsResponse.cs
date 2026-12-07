using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200017D RID: 381
	[Serializable]
	public class AbortFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x040007D3 RID: 2003
		public EntityKey Entity;

		// Token: 0x040007D4 RID: 2004
		public int ProfileVersion;
	}
}
