using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class GetLeaderboardAroundCharacterResult : PlayFabResultCommon
	{
		// Token: 0x04000CAF RID: 3247
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
