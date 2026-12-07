using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D9 RID: 217
	[Serializable]
	public class ListBuildSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x040005ED RID: 1517
		public int? PageSize;

		// Token: 0x040005EE RID: 1518
		public string SkipToken;
	}
}
