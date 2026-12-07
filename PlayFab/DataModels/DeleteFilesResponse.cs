using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200017F RID: 383
	[Serializable]
	public class DeleteFilesResponse : PlayFabResultCommon
	{
		// Token: 0x040007D8 RID: 2008
		public EntityKey Entity;

		// Token: 0x040007D9 RID: 2009
		public int ProfileVersion;
	}
}
