using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000225 RID: 549
	[Serializable]
	public class GetLeaderboardAroundPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CB0 RID: 3248
		public int? MaxResultsCount;

		// Token: 0x04000CB1 RID: 3249
		public string PlayFabId;

		// Token: 0x04000CB2 RID: 3250
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000CB3 RID: 3251
		public string StatisticName;

		// Token: 0x04000CB4 RID: 3252
		public int? Version;
	}
}
