using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000185 RID: 389
	[Serializable]
	public class GetFilesResponse : PlayFabResultCommon
	{
		// Token: 0x040007E7 RID: 2023
		public EntityKey Entity;

		// Token: 0x040007E8 RID: 2024
		public Dictionary<string, GetFileMetadata> Metadata;

		// Token: 0x040007E9 RID: 2025
		public int ProfileVersion;
	}
}
