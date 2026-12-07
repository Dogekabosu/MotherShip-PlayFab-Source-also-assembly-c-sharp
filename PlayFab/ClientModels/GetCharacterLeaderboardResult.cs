using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000219 RID: 537
	[Serializable]
	public class GetCharacterLeaderboardResult : PlayFabResultCommon
	{
		// Token: 0x04000C8C RID: 3212
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
