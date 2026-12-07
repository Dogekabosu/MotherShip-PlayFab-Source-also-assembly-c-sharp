using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class ListAssetSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x040005E7 RID: 1511
		public int? PageSize;

		// Token: 0x040005E8 RID: 1512
		public string SkipToken;
	}
}
