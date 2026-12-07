using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D7 RID: 215
	[Serializable]
	public class ListAssetSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x040005E9 RID: 1513
		public List<AssetSummary> AssetSummaries;

		// Token: 0x040005EA RID: 1514
		public int PageSize;

		// Token: 0x040005EB RID: 1515
		public string SkipToken;
	}
}
