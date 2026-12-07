using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200022A RID: 554
	[Serializable]
	public class GetLeaderboardResult : PlayFabResultCommon
	{
		// Token: 0x04000CC0 RID: 3264
		public List<PlayerLeaderboardEntry> Leaderboard;

		// Token: 0x04000CC1 RID: 3265
		public DateTime? NextReset;

		// Token: 0x04000CC2 RID: 3266
		public int Version;
	}
}
