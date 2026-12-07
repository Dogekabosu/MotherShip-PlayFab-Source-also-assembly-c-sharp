using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DA RID: 218
	[Serializable]
	public class ListBuildSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x040005EF RID: 1519
		public List<BuildSummary> BuildSummaries;

		// Token: 0x040005F0 RID: 1520
		public int PageSize;

		// Token: 0x040005F1 RID: 1521
		public string SkipToken;
	}
}
