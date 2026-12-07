using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000228 RID: 552
	[Serializable]
	public class GetLeaderboardForUsersCharactersResult : PlayFabResultCommon
	{
		// Token: 0x04000CBA RID: 3258
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
