using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200021F RID: 543
	[Serializable]
	public class GetFriendLeaderboardAroundPlayerResult : PlayFabResultCommon
	{
		// Token: 0x04000C9B RID: 3227
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x04000C9C RID: 3228
		public DateTime? NextReset;

		// Token: 0x04000C9D RID: 3229
		public int Version;
	}
}
