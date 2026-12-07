using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BE RID: 190
	[Serializable]
	public class GetMatchResult : PlayFabResultCommon
	{
		// Token: 0x040005AB RID: 1451
		public string MatchId;

		// Token: 0x040005AC RID: 1452
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x040005AD RID: 1453
		public List<string> RegionPreferences;

		// Token: 0x040005AE RID: 1454
		public ServerDetails ServerDetails;
	}
}
