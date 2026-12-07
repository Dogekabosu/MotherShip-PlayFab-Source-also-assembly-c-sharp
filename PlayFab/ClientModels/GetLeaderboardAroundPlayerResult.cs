using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000226 RID: 550
	[Serializable]
	public class GetLeaderboardAroundPlayerResult : PlayFabResultCommon
	{
		// Token: 0x04000CB5 RID: 3253
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x04000CB6 RID: 3254
		public DateTime? NextReset;

		// Token: 0x04000CB7 RID: 3255
		public int Version;
	}
}
