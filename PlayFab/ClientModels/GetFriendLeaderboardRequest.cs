using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000220 RID: 544
	[Serializable]
	public class GetFriendLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C9E RID: 3230
		public bool? IncludeFacebookFriends;

		// Token: 0x04000C9F RID: 3231
		public bool? IncludeSteamFriends;

		// Token: 0x04000CA0 RID: 3232
		public int? MaxResultsCount;

		// Token: 0x04000CA1 RID: 3233
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x04000CA2 RID: 3234
		public int StartPosition;

		// Token: 0x04000CA3 RID: 3235
		public string StatisticName;

		// Token: 0x04000CA4 RID: 3236
		public int? Version;

		// Token: 0x04000CA5 RID: 3237
		public string XboxToken;
	}
}
