using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class BuildSummary : PlayFabBaseModel
	{
		// Token: 0x040004E0 RID: 1248
		public string BuildId;

		// Token: 0x040004E1 RID: 1249
		public string BuildName;

		// Token: 0x040004E2 RID: 1250
		public DateTime? CreationTime;

		// Token: 0x040004E3 RID: 1251
		public Dictionary<string, string> Metadata;

		// Token: 0x040004E4 RID: 1252
		public List<BuildRegion> RegionConfigurations;
	}
}
