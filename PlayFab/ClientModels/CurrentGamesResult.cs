using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001FB RID: 507
	[Serializable]
	public class CurrentGamesResult : PlayFabResultCommon
	{
		// Token: 0x04000C29 RID: 3113
		public int GameCount;

		// Token: 0x04000C2A RID: 3114
		public List<GameInfo> Games;

		// Token: 0x04000C2B RID: 3115
		public int PlayerCount;
	}
}
