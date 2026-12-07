using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000182 RID: 386
	[Serializable]
	public class FinalizeFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x040007DE RID: 2014
		public EntityKey Entity;

		// Token: 0x040007DF RID: 2015
		public Dictionary<string, GetFileMetadata> Metadata;

		// Token: 0x040007E0 RID: 2016
		public int ProfileVersion;
	}
}
