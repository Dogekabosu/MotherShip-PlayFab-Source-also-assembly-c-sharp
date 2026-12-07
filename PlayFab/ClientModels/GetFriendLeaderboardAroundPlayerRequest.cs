using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	public class GetFriendLeaderboardAroundPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C93 RID: 3219
		public bool? IncludeFacebookFriends;

		// Token: 0x04000C94 RID: 3220
		public bool? IncludeSteamFriends;

		// Token: 0x04000C95 RID: 3221
		public int? MaxResultsCount;

		// Token: 0x04000C96 RID: 3222
		public string PlayFabId;

		// Token: 0x04000C97 RID: 3223
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000C98 RID: 3224
		public string StatisticName;

		// Token: 0x04000C99 RID: 3225
		public int? Version;

		// Token: 0x04000C9A RID: 3226
		public string XboxToken;
	}
}
